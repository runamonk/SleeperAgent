// Ported from the Shared submodule without WinForms: GetCursorPos replaces Cursor.Position,
// and the threads are background threads that end on their own instead of being aborted.
#nullable disable
using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;

namespace zuul
{
    public class LowLevelHooks
    {
        private delegate IntPtr LowLevelKeyboardProc(int nCode, IntPtr wParam, IntPtr lParam);  

        public delegate void LastEventTimeUpdatedHandler();
        public event LastEventTimeUpdatedHandler OnLastEventTimeUpdated;

        public delegate void KeyWasPressedHandler();
        public event KeyWasPressedHandler OnKeyWasPressed;

        public delegate void MouseWasDiddledHandler();
        public event MouseWasDiddledHandler OnMouseWasDiddled;

        public delegate void ControllerWasUsedHandler();
        public event ControllerWasUsedHandler OnControllerWasUsed;

        private bool doMouseThread = false;
        private bool doControllerThread = false;
        private const int WH_KEYBOARD_LL = 13;
        private const int WM_KEYDOWN = 0x0100;
        private const int WM_SYSKEYDOWN = 0x0104;
        private const int VK_LMBUTTON = 0x01;
        private const int VK_RMBUTTON = 0x02;
        private const int VK_MMBUTTON = 0x04;
        // The old Keys-name check only ever matched the letter keys.
        private const int VK_A = 0x41;
        private const int VK_Z = 0x5A;

        private readonly LowLevelKeyboardProc keyboardProc;

        private IntPtr keyboardHookId = IntPtr.Zero;
        private Thread mouseActivityThread;
        private Thread controllerActivityThread;

        public DateTime LastEventTime = DateTime.Now;
        public DateTime LastKeyEventTime = DateTime.Now;
        public DateTime LastMouseEventTime = DateTime.Now;
        
        // XInput state tracking
        private const int MaxControllers = 4;
        private XINPUT_STATE[] previousControllerState = new XINPUT_STATE[MaxControllers];
        private bool xinputAvailable = true;

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll")]
        public static extern short GetKeyState(int vKey);

        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern IntPtr GetModuleHandle(string lpModuleName);

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool UnhookWindowsHookEx(IntPtr hhk);

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern IntPtr SetWindowsHookEx(int idHook, LowLevelKeyboardProc lpfn, IntPtr hMod, uint dwThreadId);

        [StructLayout(LayoutKind.Sequential)]
        private struct POINT { public int X; public int Y; }

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GetCursorPos(out POINT lpPoint);

        public LowLevelHooks() 
        { 
            keyboardProc = HookCallback; 
        }

        private void checkMouseActivity()
        {
            short lButtonState = GetKeyState(VK_LMBUTTON);
            short rButtonState = GetKeyState(VK_RMBUTTON);
            short mButtonState = GetKeyState(VK_MMBUTTON);
            GetCursorPos(out POINT cursor);
            int cursorX = cursor.X;
            int cursorY = cursor.Y;

            bool WasMouseClicked(ref short oldKeyState, int key)
            {
                short tmpState = GetKeyState(key);
                if (tmpState != oldKeyState)
                {
                    oldKeyState = tmpState;
                    SetLastMouseEventTimeToNow();
                    return true;
                }

                return false;
            }

            bool HasCursorMoved()
            {
                GetCursorPos(out POINT position);
                if (cursorX != position.X || cursorY != position.Y)
                {
                    cursorX = position.X;
                    cursorY = position.Y;
                    SetLastMouseEventTimeToNow();
                    return true;
                }
                return false;
            }

            while (doMouseThread)
            {
                Thread.Sleep(100);

                if (WasMouseClicked(ref lButtonState, VK_LMBUTTON) ||
                    WasMouseClicked(ref rButtonState, VK_RMBUTTON) ||
                    WasMouseClicked(ref mButtonState, VK_MMBUTTON) || 
                    HasCursorMoved())
                   SetLastMouseEventTimeToNow();
            }
        }

        private IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode >= 0 && wParam == (IntPtr)WM_KEYDOWN && Marshal.ReadInt32(lParam) is int vkCode && vkCode >= VK_A && vkCode <= VK_Z)
            {
                SetLastKeyEventTimeToNow();
            }

            return CallNextHookEx(keyboardHookId, nCode, wParam, lParam);
        }

        private IntPtr SetHook(LowLevelKeyboardProc proc, int wParam)
        {
            using (Process curProcess = Process.GetCurrentProcess())
            using (ProcessModule curModule = curProcess.MainModule)
            {
                return SetWindowsHookEx(wParam, proc, GetModuleHandle(curModule.ModuleName), 0);
            }
        }

        public void SetLastEventTimeToNow() 
        { 
            LastEventTime = DateTime.Now;
            OnLastEventTimeUpdated?.Invoke();
        }

        public void SetLastKeyEventTimeToNow()
        {
            LastKeyEventTime = DateTime.Now;
            OnKeyWasPressed?.Invoke();
            SetLastEventTimeToNow();
        }

        public void SetLastMouseEventTimeToNow()
        {
            LastMouseEventTime = DateTime.Now;
            OnMouseWasDiddled?.Invoke();
            SetLastEventTimeToNow();
        }

        public void SetLastControllerEventTimeToNow()
        {
            SetLastEventTimeToNow();
            OnControllerWasUsed?.Invoke();
        }

        public void Start()
        {
            keyboardHookId = SetHook(keyboardProc, WH_KEYBOARD_LL);
            doMouseThread = true;
            mouseActivityThread = new Thread(new ThreadStart(checkMouseActivity));
            mouseActivityThread.IsBackground = true;
            mouseActivityThread.Start();

            // start controller thread
            doControllerThread = true;
            controllerActivityThread = new Thread(new ThreadStart(checkControllerActivity));
            controllerActivityThread.IsBackground = true;
            controllerActivityThread.Start();
        }

        public void Stop()
        {
            doMouseThread = false;
            doControllerThread = false;
            UnhookWindowsHookEx(keyboardHookId);
        }

        // --- XInput interop and controller polling ---

        [StructLayout(LayoutKind.Sequential)]
        private struct XINPUT_GAMEPAD
        {
            public ushort wButtons;
            public byte bLeftTrigger;
            public byte bRightTrigger;
            public short sThumbLX;
            public short sThumbLY;
            public short sThumbRX;
            public short sThumbRY;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct XINPUT_STATE
        {
            public uint dwPacketNumber;
            public XINPUT_GAMEPAD Gamepad;
        }

        [DllImport("xinput1_4.dll", EntryPoint = "XInputGetState")]
        private static extern int XInputGetState14(int dwUserIndex, out XINPUT_STATE pState);

        [DllImport("xinput9_1_0.dll", EntryPoint = "XInputGetState")]
        private static extern int XInputGetState91(int dwUserIndex, out XINPUT_STATE pState);

        [DllImport("xinput1_3.dll", EntryPoint = "XInputGetState")]
        private static extern int XInputGetState13(int dwUserIndex, out XINPUT_STATE pState);

        private bool TryGetXInputState(int index, out XINPUT_STATE state)
        {
            state = default(XINPUT_STATE);

            // Try each common XInput DLL until one succeeds or all fail.
            try
            {
                int r = XInputGetState14(index, out state);
                return r == 0;
            }
            catch (DllNotFoundException) { }
            catch (EntryPointNotFoundException) { }
            catch { }

            try
            {
                int r = XInputGetState91(index, out state);
                return r == 0;
            }
            catch (DllNotFoundException) { }
            catch (EntryPointNotFoundException) { }
            catch { }

            try
            {
                int r = XInputGetState13(index, out state);
                return r == 0;
            }
            catch (DllNotFoundException) { }
            catch (EntryPointNotFoundException) { }
            catch { }

            // no XInput available on this system
            xinputAvailable = false;
            return false;
        }

        private void checkControllerActivity()
        {
            // initialize previous states
            for (int i = 0; i < MaxControllers; i++)
                previousControllerState[i] = new XINPUT_STATE();

            while (doControllerThread && xinputAvailable)
            {
               
                for (int i = 0; i < MaxControllers; i++)
                {
                    XINPUT_STATE current;
                    bool connected = TryGetXInputState(i, out current);

                    if (!connected)
                        continue;

                    // compare packet number first (fast)
                    if (current.dwPacketNumber != previousControllerState[i].dwPacketNumber)
                    {
                        // detect meaningful change in buttons/axes (ignore trivial noise by thresholds)
                        var prevGamepad = previousControllerState[i].Gamepad;
                        var curGamepad = current.Gamepad;

                        bool buttonsChanged = prevGamepad.wButtons != curGamepad.wButtons;
                        bool triggerChanged = prevGamepad.bLeftTrigger != curGamepad.bLeftTrigger || prevGamepad.bRightTrigger != curGamepad.bRightTrigger;
                        bool thumbChanged =
                            Math.Abs(prevGamepad.sThumbLX - curGamepad.sThumbLX) > 1000 ||
                            Math.Abs(prevGamepad.sThumbLY - curGamepad.sThumbLY) > 1000 ||
                            Math.Abs(prevGamepad.sThumbRX - curGamepad.sThumbRX) > 1000 ||
                            Math.Abs(prevGamepad.sThumbRY - curGamepad.sThumbRY) > 1000;

                        if (buttonsChanged || triggerChanged || thumbChanged)
                        {
                            SetLastControllerEventTimeToNow();
                        }

                        previousControllerState[i] = current;
                    }
                }

                Thread.Sleep(100);
            }
        }
    }
}