using Microsoft.Toolkit.Uwp.Notifications;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace zuulSleep
{

    public partial class FormMain : Form
    {
        const int _IdleMinutes = 60;
        const int _TimerInterval = 1000;
        bool _InIdleCheck = false;
        bool _UserNotified = false;
        System.Timers.Timer _timer;
        LowLevelHooks hooks;

        public FormMain()
        {
            InitializeComponent();
        }

        private void AddToLog(string newText, bool showDateTime, bool clearLog)
        {
            if (clearLog)
                textLog.Clear();

            if (textLog.TextLength > 0)
                textLog.AppendText(Environment.NewLine);

            textLog.AppendText(showDateTime == true ? DateTime.Now.ToString() + " // " + newText : newText);
            Debug.WriteLine(DateTime.Now.ToString() + " // " + newText);
        }

        private bool AllowSleep()
        {
            List<string> output = new List<string>();
            List<string> GetStreamOutput(StreamReader stream)
            {
                //Read output in separate task to avoid deadlocks
                var outputReadTask = Task.Run(() => {
                    while (!stream.EndOfStream)
                        output.Add(stream.ReadLine());
                });
                return output;
            }

            var powercfg = new Process { StartInfo = { FileName = "powercfg" } };
            bool b = false;

            using (powercfg)
            {
                powercfg.StartInfo.Arguments = "/requests";
                powercfg.StartInfo.UseShellExecute = false;
                powercfg.StartInfo.RedirectStandardOutput = true;
                powercfg.StartInfo.CreateNoWindow = true;
                powercfg.Start();
                output = GetStreamOutput(powercfg.StandardOutput);
                powercfg.WaitForExit();
                AddToLog("AllowSleep", true, false);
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
                    return (output[i + 1] == "None.");
                }
                else
                    return true;
            }
            b = sectionInUse("DISPLAY:");
            if (b)
                b = sectionInUse("EXECUTION:");

            AddToLog("Can Sleep: " + b.ToString(), false, false);
            return b;
        }

        public void DoIdleCheck(object sender, EventArgs e)
        {
            if (!_InIdleCheck)
                _InIdleCheck = true;
            else
                return;

            var mins = Convert.ToInt32((DateTime.Now - hooks.LastEventTime).TotalMinutes);
            this.Invoke((MethodInvoker)delegate
            {
                textMins.Text = mins.ToString();
                if (mins >= _IdleMinutes)
                {
                    _timer.Stop();
                    if (AllowSleep())
                        DoSleep(false);
                    else
                    {
                        UpdateLastEventToNow();
                        _timer.Start();
                    }

                }
                else
                if ((mins + 1) == _IdleMinutes)
                    ShowNotification();
            });

            _InIdleCheck = false;
        }

        private void DoSleep(bool isManual)
        {
            AddToLog(isManual == true ? "User initiated sleep." : "Idle initiated sleep.", true, false);
            Application.SetSuspendState(PowerState.Suspend, true, true);
            UpdateLastEventToNow();
            AddToLog("Awake.", true, false);
            _timer.Start();
        }

        private void ShowNotification()
        {
            if (_UserNotified)
                return;

            _UserNotified = true;
            // https://learn.microsoft.com/en-us/windows/apps/design/shell/tiles-and-notifications/send-local-toast?tabs=uwp
            new ToastContentBuilder()
                //.AddArgument("action", "viewConversation")
                //.AddArgument("conversationId", 9813)
                .SetToastDuration(ToastDuration.Short)
                .AddText(Environment.MachineName + " going to sleep at " + DateTime.Now.AddMinutes(1).ToString())
                .AddText("Tap a keyboard or mouse button to reset the idle timer.")
                .Show();
        }

        private void UpdateLastEventToNow()
        {
            hooks.LastEventTime = DateTime.Now;
            textMins.Text = "0";
            _UserNotified = false;
        }

        private void BtnCheck_Click(object sender, EventArgs e)
        {
            AllowSleep();
        }

        private void BtnSleep_Click(object sender, EventArgs e)
        {
            DoSleep(true);
        }

        private void rbToggle_CheckedChanged(object sender, EventArgs e)
        {
            if (rbOn.Checked)
            {
                _timer.Start();
                AddToLog("Timer started.", true, false);
            }
            else
            {
                _timer.Stop();
                AddToLog("Timer stopped.", true, false);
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
            DoSleep(true);
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Minimized;
            textMins.Text = "0";
            hooks = new LowLevelHooks();
            hooks.Start();

            _timer = new System.Timers.Timer();
            _timer.Interval = _TimerInterval; 
            _timer.Elapsed += DoIdleCheck;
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
    }
}
