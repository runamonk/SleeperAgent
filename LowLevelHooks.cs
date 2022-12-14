using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace zuulSleep
{ 
    public class LowLevelHooks
    {
        private const int WH_KEYBOARD_LL = 13;
        private const int WH_MOUSE_LL = 14;

        private const int WM_KEYDOWN = 0x0100;
        private const int WM_SYSKEYDOWN = 0x0104;
        //private const int WM_KEYUP = 0x101;
        //private const int WM_SYSKEYUP = 0x105;
        private const int WM_LBUTTONDOWN = 0x0201;
        //private const int WM_LBUTTONUP = 0x0202;
        //private const int WM_MOUSEMOVE = 0x0200;
        private const int WM_MOUSEWHEEL = 0x020A;
        private const int WM_RBUTTONDOWN = 0x0204;
        //private const int WM_RBUTTONUP = 0x0205;


        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern IntPtr SetWindowsHookEx(int idHook, LowLevelKeyboardProc lpfn, IntPtr hMod, uint dwThreadId);

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool UnhookWindowsHookEx(IntPtr hhk);

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);

        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern IntPtr GetModuleHandle(string lpModuleName);

        public delegate IntPtr LowLevelKeyboardProc(int nCode, IntPtr wParam, IntPtr lParam);
        
        public DateTime LastEventTime = DateTime.Now;

        private LowLevelKeyboardProc _proc;
        private IntPtr _KeyboardHookID = IntPtr.Zero;
        private IntPtr _MouseHookID = IntPtr.Zero;

        public LowLevelHooks()
        {
            _proc = HookCallback;
        }

        public void Start()
        {
            _MouseHookID = SetHook(_proc, WH_MOUSE_LL);
            _KeyboardHookID = SetHook(_proc, WH_KEYBOARD_LL);
        }

        public void Stop()
        {
            UnhookWindowsHookEx(_KeyboardHookID);
            UnhookWindowsHookEx(_MouseHookID);
        }

        private IntPtr SetHook(LowLevelKeyboardProc proc, int wParam)
        {
            using (Process curProcess = Process.GetCurrentProcess())
            using (ProcessModule curModule = curProcess.MainModule)
            {
                return SetWindowsHookEx(wParam, proc, GetModuleHandle(curModule.ModuleName), 0);
            }
        }

        private IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam)
        {
            var _hookID = IntPtr.Zero;

            if (nCode >= 0 && wParam == (IntPtr)WM_KEYDOWN || wParam == (IntPtr)WM_SYSKEYDOWN)
            {
                LastEventTime = DateTime.Now;
                _hookID = _KeyboardHookID;

            }
            else
            if (nCode >= 0 && wParam == (IntPtr)WM_MOUSEWHEEL || wParam == (IntPtr)WM_RBUTTONDOWN || wParam == (IntPtr)WM_LBUTTONDOWN)
            {
                LastEventTime = DateTime.Now;
                _hookID = _MouseHookID;
            }
            return CallNextHookEx(_hookID, nCode, wParam, lParam);
        }
    }
}
