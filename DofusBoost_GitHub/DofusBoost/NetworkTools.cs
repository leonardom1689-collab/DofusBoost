using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.NetworkInformation;
using System.Threading;
using System.Threading.Tasks;

namespace LMGameBooster.Dofus
{
    /// <summary>Monitor de ping (promedio, jitter, pérdida) + limpiar DNS.</summary>
    public class NetworkTools : IDisposable
    {
        readonly Queue<long> _samples = new();   // -1 = pérdida
        readonly Timer _timer;
        public string Host { get; set; } = "1.1.1.1";   // cámbialo por un host de Ankama si lo conoces
        public event Action<PingStats>? Updated;

        public record PingStats(long Last, double Avg, double Jitter, double LossPercent, string Verdict);

        public NetworkTools() => _timer = new Timer(async _ => await Sample(), null, Timeout.Infinite, Timeout.Infinite);
        public void Start() => _timer.Change(0, 2000);
        public void Stop() => _timer.Change(Timeout.Infinite, Timeout.Infinite);

        async Task Sample()
        {
            long ms = -1;
            try { using var p = new Ping(); var r = await p.SendPingAsync(Host, 1500); if (r.Status == IPStatus.Success) ms = r.RoundtripTime; }
            catch { }
            lock (_samples) { _samples.Enqueue(ms); while (_samples.Count > 30) _samples.Dequeue(); }
            Updated?.Invoke(Compute());
        }

        PingStats Compute()
        {
            long[] s; lock (_samples) s = _samples.ToArray();
            var ok = s.Where(x => x >= 0).ToArray();
            double loss = s.Length == 0 ? 0 : 100.0 * (s.Length - ok.Length) / s.Length;
            double avg = ok.Length > 0 ? ok.Average() : 0;
            double jit = ok.Length > 1 ? ok.Zip(ok.Skip(1), (a, b) => Math.Abs(b - a)).Average() : 0;
            string v = loss > 2 || avg > 150 ? "Tu internet está fallando (no es la PC)"
                     : jit > 30 ? "Conexión inestable (jitter alto)"
                     : "Conexión OK";
            return new PingStats(s.LastOrDefault(), avg, jit, loss, v);
        }

        public static bool FlushDns()
        {
            try
            {
                var psi = new ProcessStartInfo("ipconfig", "/flushdns") { CreateNoWindow = true, UseShellExecute = false };
                using var p = Process.Start(psi)!; p.WaitForExit(5000); return p.ExitCode == 0;
            }
            catch { return false; }
        }

        public void Dispose() => _timer.Dispose();
    }
}
