using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using static System.Windows.Forms.AxHost;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using ThreadState = System.Threading.ThreadState;

namespace zuulSleep
{

    public partial class FormMain : Form
    {
        const int _IdleMinutes = 60;
        bool StopThread = false;
        bool appRequestSleep = false;

        LowLevelHooks hooks = new LowLevelHooks();
        Thread _TIdleCheck;
        ThreadStart _TIdleStart;

        public FormMain()
        {
            InitializeComponent();
            SystemEvents.PowerModeChanged += OnPowerModeChanged;
        }

        private void OnPowerModeChanged(object sender, PowerModeChangedEventArgs e)
        {
            if (!appRequestSleep)
            {
                hooks.SetLastEventTimeToNow();
                if (e.Mode == PowerModes.Suspend)
                    AddToLog("System initiated sleep.", true, false, false);
                else
                if (e.Mode == PowerModes.Resume)
                    AddToLog("System awake.", true, false, false);
            }
        }


        private void AddToLog(string newText, bool showDateTime, bool clearLog, bool addExtraSpace = false)
        {
            if (clearLog)
                textLog.Clear();
            
            if (textLog.TextLength > 0)
                textLog.AppendText(Environment.NewLine);
            if (addExtraSpace)
                textLog.AppendText(Environment.NewLine);

            textLog.AppendText(showDateTime == true ? DateTime.Now.ToString() + " // " + newText : newText);
        }

        private bool AllowSleep()
        {
            List<string> output = new List<string>();
            var powercfg = new Process { StartInfo = { FileName = "powercfg" } };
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

                AddToLog("AllowSleep", true, false, true);
                AddToLog("", false, false);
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

            bool sectionInUse(string sectionName)
            {
                var i = output.IndexOf(sectionName);

                if (i > -1)
                {
                    return !(output[i + 1] == "None.");
                }
                else
                    return true;
            }
            b = sectionInUse("DISPLAY:");
            if (!b)
                b = sectionInUse("EXECUTION:");
            if (!b)
                b = sectionInUse("SYSTEM:");
           

            AddToLog("Last Input Event: " + hooks.LastEventTime, false, false);
            AddToLog("Can Sleep: " + (!b).ToString(), false, false);

            output.Clear();
            output = null;
            powercfg = null;

            return !b;
        }

        public void DoIdleCheck()
        {
            void doCheck()
            {
                if (Convert.ToInt32((DateTime.Now - hooks.LastEventTime).TotalMinutes) >= _IdleMinutes)
                {
                    if (AllowSleep())
                        DoSleep(false);
                    else
                    {
                        hooks.SetLastEventTimeToNow();
                    }
                }
            }
           
            while (!StopThread)
            {
                Thread.Sleep(60000);
                if (InvokeRequired)
                    this.Invoke((MethodInvoker)delegate
                    {
                        doCheck();
                    });
                    else
                        doCheck();
            }
        }

        private void DoSleep(bool isManual)
        {
            appRequestSleep = true;
            AddToLog(isManual == true ? "User initiated sleep." : "Idle initiated sleep.", true, false);
            Application.SetSuspendState(PowerState.Suspend, true, true);
            hooks.SetLastEventTimeToNow();         
            appRequestSleep = false;
        }

        private void BtnCheck_Click(object sender, EventArgs e)
        {
            AllowSleep();
        }

        private void BtnSleep_Click(object sender, EventArgs e)
        {
            Hide();
            DoSleep(true);
        }

        private void rbToggle_CheckedChanged(object sender, EventArgs e)
        {
            if (rbOn.Checked)
            {
                StopThread = false;
                _TIdleStart = new ThreadStart(DoIdleCheck);
                _TIdleCheck = new Thread(_TIdleStart);
                _TIdleCheck.IsBackground = true;
                _TIdleCheck.Start();
                hooks.Start();
                AddToLog("Monitoring started.", true, false);
            }
            else
            {
                StopThread = true;
                hooks.Stop();
                AddToLog("Monitoring stopped.", true, false);
            }
            menuToggle.Checked = rbOn.Checked;
        }

        private void FormMain_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
                Hide();
        }

        private void BtnHide_Click(object sender, EventArgs e)
        {
            Hide();
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void menuClose_Click(object sender, EventArgs e)
        {
            Close();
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

        private void menuSleep_Click(object sender, EventArgs e)
        {
            Hide();
            DoSleep(true);
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Minimized;
            rbOn.CheckedChanged += rbToggle_CheckedChanged;
            rbOn.Checked = true;
        }

        private void FormMain_Resize(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Minimized)
            {
                Hide();                
            }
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

        private void FormMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            SystemEvents.PowerModeChanged -= OnPowerModeChanged;
            hooks.Stop();
            StopThread = true;
            if(_TIdleCheck.ThreadState == ThreadState.Running)
                _TIdleCheck.Abort();           
        }

        private void FormMain_Activated(object sender, EventArgs e)
        {
            // scroll the textLog to the bottom.
            textLog.Focus();
            int i = textLog.TextLength;
            textLog.Select(i, i);
            textLog.ScrollToCaret();
        }
    }
}
