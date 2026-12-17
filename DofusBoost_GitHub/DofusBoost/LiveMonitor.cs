using System;
using System.Diagnostics;
using System.Linq;
using System.Management;
using System.Threading;

namespace LMGameBooster.Dofus
{
    /// <summary>CPU, GPU y temperatura en vivo con alertas de sobrecalentamiento.</summary>
    public class LiveMonitor : IDisposable
    {
        readonly Timer _timer;
        readonly PerformanceCounter _cpu = new("Processor", "% Processor Time", "_Total");
        PerformanceCounter[]? _gpu;
        int _hotTicks;

        public double CpuTempWarn { get; set; } = 85;     // °C
        public double GpuLoadWarn { get; set; } = 98;     // %
        public double CpuLoadWarn { get; set; } = 95;     // % sostenido
        /// <summary>Si usas LibreHardwareMonitor, asigna aquí tu lector de temperatura (más fiable que WMI).</summary>
        public Func<double?>? TempProvider { get; set; }

        public record Reading(double Cpu, double Gpu, double? TempC);
        public event Action<Reading>? Updated;
        public event Action<string>? Alert;

        public LiveMonitor() { _timer = new Timer(_ => Tick(), null, Timeout.Infinite, Timeout.Infinite); _cpu.NextValue(); }
        public void Start() => _timer.Change(0, 1500);
        public void Stop() => _timer.Change(Timeout.Infinite, Timeout.Infinite);

        void Tick()
        {
            try
            {
                double cpu = _cpu.NextValue(), gpu = ReadGpu();
                double? t = TempProvider?.Invoke() ?? ReadAcpiTemp();
                Updated?.Invoke(new Reading(cpu, gpu, t));

                if (t is double tt && tt >= CpuTempWarn) Alert?.Invoke($"🔥 Temperatura alta: {tt:F0} °C");
                _hotTicks = cpu >= CpuLoadWarn ? _hotTicks + 1 : 0;
                if (_hotTicks == 7) Alert?.Invoke("⚠️ CPU al máximo de forma sostenida: cierra programas o baja cuentas");
                if (gpu >= GpuLoadWarn) Alert?.Invoke("⚠️ GPU al límite");
            }
            catch { }
        }

        double ReadGpu()
        {
            try
            {
                if (_gpu == null)
                {
                    var cat = new PerformanceCounterCategory("GPU Engine");
                    _gpu = cat.GetInstanceNames().Where(n => n.Contains("engtype_3D"))
                              .Select(n => new PerformanceCounter("GPU Engine", "Utilization Percentage", n)).ToArray();
                }
                return Math.Min(100, _gpu.Sum(c => { try { return c.NextValue(); } catch { return 0; } }));
            }
            catch { _gpu = null; return 0; }
        }

        static double? ReadAcpiTemp()
        {
            try
            {
                using var s = new ManagementObjectSearcher(@"root\WMI", "SELECT CurrentTemperature FROM MSAcpi_ThermalZoneTemperature");
                var vals = s.Get().Cast<ManagementObject>().Select(o => Convert.ToDouble(o["CurrentTemperature"]) / 10.0 - 273.15).ToArray();
                return vals.Length > 0 ? vals.Max() : null;
            }
            catch { return null; }
        }

        public void Dispose() => _timer.Dispose();
    }
}
