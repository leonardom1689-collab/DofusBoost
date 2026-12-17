using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows.Interop;

namespace LMGameBooster.Dofus
{
    /// <summary>Cuadrícula de cuentas + atajos: Ctrl+Alt+→ / ← saltan entre cuentas, Ctrl+Alt+G ordena.</summary>
    public class WindowOrganizer
    {
        const int ID_NEXT = 9001, ID_PREV = 9002, ID_GRID = 9003;
        const uint MOD_CTRL_ALT = 0x0002 | 0x0001, VK_RIGHT = 0x27, VK_LEFT = 0x25, VK_G = 0x47;
        IntPtr _hwnd;
        readonly Func<IEnumerable<Process>> _getDofus;
        public int Columns { get; set; } = 2;

        public WindowOrganizer(Func<IEnumerable<Process>> getDofus) => _getDofus = getDofus;

        /// <summary>Llamar desde MainWindow.OnSourceInitialized: org.Register(this) </summary>
        public void Register(System.Windows.Window window)
        {
            _hwnd = new WindowInteropHelper(window).Handle;
            HwndSource.FromHwnd(_hwnd).AddHook(WndProc);
            Native.RegisterHotKey(_hwnd, ID_NEXT, MOD_CTRL_ALT, VK_RIGHT);
            Native.RegisterHotKey(_hwnd, ID_PREV, MOD_CTRL_ALT, VK_LEFT);
            Native.RegisterHotKey(_hwnd, ID_GRID, MOD_CTRL_ALT, VK_G);
        }

        public void Unregister()
        {
            foreach (var id in new[] { ID_NEXT, ID_PREV, ID_GRID }) Native.UnregisterHotKey(_hwnd, id);
        }

        IntPtr WndProc(IntPtr h, int msg, IntPtr w, IntPtr l, ref bool handled)
        {
            if (msg == Native.WM_HOTKEY)
            {
                switch (w.ToInt32())
                {
                    case ID_NEXT: Cycle(+1); handled = true; break;
                    case ID_PREV: Cycle(-1); handled = true; break;
                    case ID_GRID: ArrangeGrid(); handled = true; break;
                }
            }
            return IntPtr.Zero;
        }

        List<IntPtr> Windows()
            => _getDofus().Select(p => { try { p.Refresh(); return p.MainWindowHandle; } catch { return IntPtr.Zero; } })
                          .Where(h => h != IntPtr.Zero && Native.IsWindowVisible(h)).ToList();

        public void ArrangeGrid()
        {
            var wins = Windows();
            if (wins.Count == 0) return;
            var wa = new Native.RECT();
            Native.SystemParametersInfo(Native.SPI_GETWORKAREA, 0, ref wa, 0);
            int cols = Math.Max(1, Math.Min(Columns, wins.Count));
            int rows = (int)Math.Ceiling(wins.Count / (double)cols);
            int w = (wa.Right - wa.Left) / cols, h = (wa.Bottom - wa.Top) / rows;
            for (int i = 0; i < wins.Count; i++)
            {
                if (Native.IsIconic(wins[i])) Native.ShowWindow(wins[i], Native.SW_RESTORE);
                Native.SetWindowPos(wins[i], IntPtr.Zero, wa.Left + (i % cols) * w, wa.Top + (i / cols) * h, w, h,
                                    Native.SWP_NOZORDER | Native.SWP_SHOWWINDOW);
            }
        }

        public void Cycle(int dir)
        {
            var wins = Windows();
            if (wins.Count < 2) return;
            var fg = Native.GetForegroundWindow();
            int idx = wins.IndexOf(fg);
            int next = idx < 0 ? 0 : (idx + dir + wins.Count) % wins.Count;
            Focus(wins[next]);
        }

        static void Focus(IntPtr h)
        {
            if (Native.IsIconic(h)) Native.ShowWindow(h, Native.SW_RESTORE);
            Native.GetWindowThreadProcessId(Native.GetForegroundWindow(), out _);
            uint fgThread = Native.GetWindowThreadProcessId(Native.GetForegroundWindow(), out _);
            uint me = Native.GetCurrentThreadId();
            Native.AttachThreadInput(me, fgThread, true);
            Native.SetForegroundWindow(h);
            Native.AttachThreadInput(me, fgThread, false);
        }
    }
}
