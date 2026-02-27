using System;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;

namespace AutoTyperWinForms
{
    public static class WindowFocus
    {
        [DllImport("user32.dll")] private static extern bool SetForegroundWindow(IntPtr hWnd);
        [DllImport("user32.dll")] private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);
        [DllImport("user32.dll")] private static extern bool IsIconic(IntPtr hWnd);

        private const int SW_RESTORE = 9;

        public static bool FocusFirstWindowOfProcess(params string[] processNames)
        {
            foreach (var name in processNames)
            {
                var proc = Process.GetProcessesByName(name)
                    .FirstOrDefault(p => p.MainWindowHandle != IntPtr.Zero);

                if (proc == null) continue;

                var hWnd = proc.MainWindowHandle;

                if (IsIconic(hWnd))
                    ShowWindow(hWnd, SW_RESTORE);
                else
                    ShowWindow(hWnd, SW_RESTORE);

                return SetForegroundWindow(hWnd);
            }
            return false;
        }
    }
}