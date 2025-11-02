using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Win32;
using ThreadState = System.Threading.ThreadState;

//test
namespace zuul
{
    public partial class FormMain : Form
    {
        private const int IdleMinutes = 60;

        private readonly LowLevelHooks _hooks = new LowLevelHooks();
        private bool _appRequestSleep;
        private bool _stopThread;
        private Thread _tIdleCheck;

        public FormMain()
        {
            InitializeComponent();
            SystemEvents.PowerModeChanged += OnPowerModeChanged;
        }


        private void AddToLog(string newText, bool showDateTime, bool clearLog, bool addExtraSpace = false)
        {
            if (clearLog)
                textLog.Clear();

            if (textLog.TextLength > 0)
                textLog.AppendText(Environment.NewLine);
            if (addExtraSpace)
                textLog.AppendText(Environment.NewLine);

            textLog.AppendText(showDateTime ? DateTime.Now + " // " + newText : newText);
        }

        private bool AllowSleep()
        {
            List<string> output = new List<string>();
            Process powercfg = new Process { StartInfo = { FileName = "powercfg" } };
            bool b = false;

            using (powercfg)
            {
                powercfg.StartInfo.Arguments = "/requests";
                powercfg.StartInfo.UseShellExecute = false;
                powercfg.StartInfo.RedirectStandardOutput = true;
                powercfg.StartInfo.CreateNoWindow = true;
                powercfg.Start();

                while (!powercfg.StandardOutput.EndOfStream)
                    output.Add(powercfg.StandardOutput.ReadLine());

                powercfg.WaitForExit();

                AddToLog("AllowSleep",                                       true,  false, true);
                AddToLog("",                                                 false, false);
                AddToLog(string.Join(Environment.NewLine, output.ToArray()), false, false);

                /*
                DISPLAY:
                [PROCESS] \Device\HarddiskVolume5\Program Files(x86)\Microsoft\Edge\Application\msedge.exe
                Video Wake Lock

                SYSTEM:
                [DRIVER] USB Audio Device(USB\VID_0951 & PID_1718 & MI_00\8 & 81ccb0f & 0 & 0000)
                An audio stream is currently in use.
                [DRIVER] Legacy Kernel Caller

                AWAYMODE:
                None.

                EXECUTION:
                [PROCESS] \Device\HarddiskVolume5\Program Files(x86)\Microsoft\Edge\Application\msedge.exe
                Playing audio

                PERFBOOST:
                None.

                ACTIVELOCKSCREEN:
                None.
                */
            }

            bool SectionInUse(string sectionName)
            {
                int i = output.IndexOf(sectionName);

                if (i > -1)
                    return !(output[i + 1] == "None.");
                else
                    return false;
            }

            b = SectionInUse("DISPLAY:");
            if (!b)
                b = SectionInUse("EXECUTION:");
            if (!b)
                b = SectionInUse("SYSTEM:");

            // checks to see if we have app titles running that we want to keep us awake.
            string[] keepawakeList = ConfigurationManager.AppSettings["keepawake"].ToLower().Split(',');

            if (!b && keepawakeList.Count() > 0 && keepawakeList[0].Trim() != "")
            {
                var plist = Process.GetProcesses();
                // check to see if any of our defined processes are there.
                foreach (var p in plist)
                {
                    string title = p.MainWindowTitle.ToLower().Trim();
                    if (string.IsNullOrEmpty(title))
                        continue;

                    Console.WriteLine("Process: " + title);

                    foreach (string s in keepawakeList)
                    {
                        Console.WriteLine(s + " in " + title + " :" + title.Contains(s.Trim()));
                        if (title.Contains(s.Trim()))
                        {
                            b = true;

                            AddToLog("Keepawake process: " + title + " found.", false, false);
                            break;
                        }
                    }
                    if (b) break;
                }
            }


            AddToLog("Last Input Event: " + _hooks.LastEventTime, false, false);
            AddToLog("Can Sleep: " + !b,                          false, false);

            output.Clear();
            output = null;
            powercfg = null;

            return !b;
        }

        public void DoIdleCheck()
        {
            void DoCheck()
            {
                if (Convert.ToInt32((DateTime.Now - _hooks.LastEventTime).TotalMinutes) >= IdleMinutes)
                {
                    if (AllowSleep())
                        DoSleep(false);
                    else
                        _hooks.SetLastEventTimeToNow();
                }
            }

            while (!_stopThread)
            {
                Thread.Sleep(60000);
                if (InvokeRequired)
                    Invoke((MethodInvoker)delegate { DoCheck(); });
                else
                    DoCheck();
            }
        }

        private void DoSleep(bool isManual)
        {
            _appRequestSleep = true;
            AddToLog(isManual ? "User initiated sleep." : "Idle initiated sleep.", true, false);
            Application.SetSuspendState(PowerState.Suspend, true, true);
            _hooks.SetLastEventTimeToNow();
            _appRequestSleep = false;
        }

        private void BtnCheck_Click(object sender, EventArgs e) { AllowSleep(); }

        private void BtnClose_Click(object sender, EventArgs e) { Close(); }

        private void BtnHide_Click(object sender, EventArgs e) { Hide(); }

        private void BtnSleep_Click(object sender, EventArgs e)
        {
            Hide();
            DoSleep(true);
        }

        private void FormMain_Activated(object sender, EventArgs e)
        {
            // scroll the textLog to the bottom.
            textLog.Focus();
            int i = textLog.TextLength;
            textLog.Select(i, i);
            textLog.ScrollToCaret();
        }

        private void FormMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            SystemEvents.PowerModeChanged -= OnPowerModeChanged;
            _hooks.Stop();
            _stopThread = true;
            if (_tIdleCheck.ThreadState == ThreadState.Running)
                _tIdleCheck.Abort();
        }

        private void FormMain_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
                Hide();
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Minimized;
            rbOn.CheckedChanged += rbToggle_CheckedChanged;
            rbOn.Checked = true;
        }

        private void FormMain_Resize(object sender, EventArgs e)
        {
            if (WindowState == FormWindowState.Minimized) Hide();
        }

        private void FormMain_Shown(object sender, EventArgs e)
        {
            // first time the form loads the opactiy is set to zero (intentionally). Reset the Opacity and Hide the form. This way it can be 
            // minimized to the tray and restored from the tray.
            if (Opacity < 100)
            {
                Hide();
                Opacity = 100;
            }
        }

        private void menuClose_Click(object sender, EventArgs e) { Close(); }

        private void menuSleep_Click(object sender, EventArgs e)
        {
            Hide();
            DoSleep(true);
        }

        private void menuToggle_Click(object sender, EventArgs e)
        {
            if (rbOn.Checked)
                rbOff.Checked = true;
            else
                rbOn.Checked = true;
            menuToggle.Checked = rbOn.Checked;
        }

        private void notifyIcon1_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Show();
                WindowState = FormWindowState.Normal;
            }
        }

        private void OnPowerModeChanged(object sender, PowerModeChangedEventArgs e)
        {
            if (!_appRequestSleep)
            {
                _hooks.SetLastEventTimeToNow();
                if (e.Mode == PowerModes.Suspend)
                    AddToLog("System initiated sleep.", true, false);
                else if (e.Mode == PowerModes.Resume)
                    AddToLog("System awake.", true, false);
            }
        }

        private void rbToggle_CheckedChanged(object sender, EventArgs e)
        {
            if (rbOn.Checked)
            {
                _stopThread = false;
                _tIdleCheck = new Thread(() => DoIdleCheck());
                _tIdleCheck.IsBackground = true;
                _tIdleCheck.Start();
                _hooks.Start();
                AddToLog("Monitoring started.", true, false);
            }
            else
            {
                _stopThread = true;
                _hooks.Stop();
                AddToLog("Monitoring stopped.", true, false);
            }

            menuToggle.Checked = rbOn.Checked;
        }
    }
}