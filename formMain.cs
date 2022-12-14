using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace zuulSleep
{

    public partial class FormMain : Form
    {
        const byte VK_F24 = 0x87;
        const int maxIdleMinutes = 60;

        [DllImport("user32.dll")]
        static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, int dwExtraInfo);

        [DllImport("user32.dll")]
        private static extern bool GetLastInputInfo(ref LASTINPUTINFO plii);

        internal struct LASTINPUTINFO
        {
            public uint cbSize;
            public uint dwTime;
        }

        public static TimeSpan GetInputIdleTime()
        {
            var plii = new LASTINPUTINFO();
            plii.cbSize = (UInt32)Marshal.SizeOf(plii);

            if (GetLastInputInfo(ref plii))
            {
                return TimeSpan.FromMilliseconds(Environment.TickCount - plii.dwTime);
            }
            else
            {
                throw new Win32Exception(Marshal.GetLastWin32Error());
            }
        }

        Timer _timer;

        public FormMain()
        {
            InitializeComponent();          
            Hide();

            _timer = new Timer();
            _timer.Interval = 1000;
            _timer.Tick += DoIdleCheck;
            rbOn.CheckedChanged += rbToggle_CheckedChanged;
            rbOff.CheckedChanged += rbToggle_CheckedChanged;
            rbOn.Checked = true;
            menuToggle.Checked = true;
        }

        private void AddToLog(string newText, bool showDateTime, bool clearLog)
        {
            if (clearLog)
                textLog.Clear();

            if (showDateTime)
            {
                textLog.AppendText(Environment.NewLine + "-----------------------------------------" + Environment.NewLine);
                textLog.AppendText(DateTime.Now.ToString());
                textLog.AppendText(Environment.NewLine + "-----------------------------------------" + Environment.NewLine);
            }
            else
            {
                textLog.AppendText(Environment.NewLine);
            }
            textLog.AppendText(newText);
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

            // force the idle time to reset by issuing a virtual keypress.
            // https://learn.microsoft.com/en-us/windows/win32/inputdev/virtual-key-codes

            keybd_event(VK_F24, 0, 0, 0); 
            var powercfg = new Process { StartInfo = { FileName = "powercfg" } };
            bool b = false;

            using (powercfg)
            {
                powercfg.StartInfo.Arguments = "/requests";
                powercfg.StartInfo.UseShellExecute = false;
                powercfg.StartInfo.RedirectStandardOutput = true;
                powercfg.Start();
                output = GetStreamOutput(powercfg.StandardOutput);
                powercfg.WaitForExit();
                AddToLog(string.Join(Environment.NewLine, output.ToArray()), true, true);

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

            return b;
        }

        public void DoIdleCheck(object sender, EventArgs e)
        {
            textSeconds.Text = GetInputIdleTime().Seconds.ToString();
            textMins.Text = GetInputIdleTime().Minutes.ToString();
            if (GetInputIdleTime().Minutes >= maxIdleMinutes)
            {
                _timer.Stop();
                if (AllowSleep())
                    DoSleep(false);
                else
                    _timer.Start();
            }         
        }
        
        private void DoSleep(bool isManual)
        {
            AddToLog(isManual == true ? "User initiated sleep." : "Idle initiated sleep.", true, false);
            _timer.Start();
            Application.SetSuspendState(PowerState.Suspend, true, true);
            AddToLog("Awake.", true, false);
        }

        private void ToggleVis()
        {
            if (Opacity == 0)
            {
                Opacity = 100;
                Show();               
                ShowInTaskbar = true;
            }
            else
            {
                Opacity = 0;
                Hide();
                ShowInTaskbar = false;
            }
        }

        private void BtnCheck_Click(object sender, EventArgs e)
        {
            var b = AllowSleep();
            AddToLog("Can Sleep: " + b.ToString(), false, false);
        }

        private void BtnSleep_Click(object sender, EventArgs e)
        {
            DoSleep(true);
        }

        private void rbToggle_CheckedChanged(object sender, EventArgs e)
        {
            if (rbOn.Checked)
                _timer.Start();
            else
                _timer.Stop();
        }

        private void FormMain_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
                ToggleVis();
        }

        private void BtnHide_Click(object sender, EventArgs e)
        {
            ToggleVis();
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
                ToggleVis();
        }

        private void menuSleep_Click(object sender, EventArgs e)
        {
            DoSleep(true);
        }
    }
}
