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
            // removed all the powercfg code since it required admin rights to run and I don't really need that functionality anymore.

            // checks to see if we have app titles running that we want to keep us awake.
            string[] keepawakeList = ConfigurationManager.AppSettings["keepawake"].ToLower().Split(',');
            bool keepAwake = false;

            if (keepawakeList.Count() > 0 && keepawakeList[0].Trim() != "")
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
                            keepAwake = true;

                            AddToLog("Keepawake process: " + title + " found.", false, false);
                            break;
                        }
                    }
                    if (keepAwake) break;
                }
            }

            AddToLog("Last Input Event: " + _hooks.LastEventTime, false, false);
            AddToLog("Can Sleep: " + !keepAwake,                          false, false);

            output.Clear();
            output = null;

            return !keepAwake;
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