using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;

namespace LMGameBooster.Dofus
{
    /// <summary>Ventana activa = prioridad Alta; cuentas en segundo plano = prioridad baja.</summary>
    public class PriorityManager : IDisposable
    {
        readonly Timer _timer;
        readonly Dictionary<int, ProcessPriorityClass> _original = new();
        readonly Func<IEnumerable<Process>> _getDofus;
        public ProcessPriorityClass Foreground { get; set; } = ProcessPriorityClass.High;
        // BelowNormal evita que las cuentas de fondo se "mueran" (desconexiones). Cambia a Idle si quieres "Baja" total.
        public ProcessPriorityClass Background { get; set; } = ProcessPriorityClass.BelowNormal;

        public PriorityManager(Func<IEnumerable<Process>> getDofus)
        {
            _getDofus = getDofus;
            _timer = new Timer(_ => Tick(), null, Timeout.Infinite, Timeout.Infinite);
        }

        public void Start() => _timer.Change(0, 400);
        public void Stop() { _timer.Change(Timeout.Infinite, Timeout.Infinite); Restore(); }

        void Tick()
        {
            try
            {
                Native.GetWindowThreadProcessId(Native.GetForegroundWindow(), out uint fgPid);
                foreach (var p in _getDofus())
                {
                    try
                    {
                        if (!_original.ContainsKey(p.Id)) _original[p.Id] = p.PriorityClass;
                        var want = p.Id == fgPid ? Foreground : Background;
                        if (p.PriorityClass != want) p.PriorityClass = want;
                    }
                    catch { /* proceso cerrado o sin permisos */ }
                }
            }
            catch { }
        }

        void Restore()
        {
            foreach (var kv in _original.ToList())
            {
                try { using var p = Process.GetProcessById(kv.Key); p.PriorityClass = kv.Value; } catch { }
            }
            _original.Clear();
        }

        public void Dispose() { _timer.Dispose(); }
    }
}
