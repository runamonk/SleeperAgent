using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace zuulSleep
{

    public partial class FormMain : Form
    {
        [DllImport("User32.dll")]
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
            _timer = new Timer();
            _timer.Interval = 1000;
            _timer.Start();
            _timer.Tick += DoIdleCheck;
        }

        public void DoIdleCheck(object sender, EventArgs e)
        {
            int idleMin = GetInputIdleTime().Minutes;
            int maxIdleMin = 60;
            textMins.Text = idleMin.ToString();

            if (idleMin >= maxIdleMin) 
            { 

            }
            else
            {             
                textSeconds.Text = GetInputIdleTime().Seconds.ToString();
            }
        }
        
        private void button1_Click(object sender, EventArgs e)
        {
            Application.SetSuspendState(PowerState.Suspend, true, true);
        }

        private void textIdle_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
