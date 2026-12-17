using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;

namespace LMGameBooster.Dofus
{
    /// <summary>
    /// Orquestador. Detecta Dofus, activa el perfil según nº de cuentas y restaura al cerrar.
    /// Requiere ejecutar la app como Administrador.
    /// </summary>
    public class DofusBooster : IDisposable
    {
        // Añade aquí otros nombres de proceso si los tuyos son distintos (Dofus 3 = "Dofus"; Retro = "Dofus Retro")
        public string[] ProcessNames { get; set; } = { "Dofus", "Dofus Retro", "DofusRetro" };

        public readonly SystemTweaks Tweaks = new();
        public readonly PriorityManager Priority;
        public readonly WindowOrganizer Organizer;
        public readonly NetworkTools Network = new();
        public readonly LiveMonitor Monitor = new();
        public List<DofusProfile> Profiles = DofusProfile.Load();

        public bool AutoMode { get; set; } = true;
        public bool IsActive { get; private set; }
        public DofusProfile? ActiveProfile { get; private set; }
        public event Action<string>? Log;
        public event Action<bool, int>? StateChanged;   // (activo, nº cuentas)

        readonly Timer _watch, _standby;
        int _lastCount;

        public DofusBooster()
        {
            Priority = new PriorityManager(GetDofus);
            Organizer = new WindowOrganizer(GetDofus);
            Tweaks.Log += m => Log?.Invoke(m);
            _watch = new Timer(_ => Watch(), null, Timeout.Infinite, Timeout.Infinite);
            _standby = new Timer(_ => { if (IsActive && ActiveProfile?.ClearStandbyRam == true) Tweaks.ClearStandbyList(); }, null, Timeout.Infinite, Timeout.Infinite);
        }

        public IEnumerable<Process> GetDofus()
            => ProcessNames.SelectMany(n => { try { return Process.GetProcessesByName(n); } catch { return Array.Empty<Process>(); } });

        /// <summary>Modo automático: vigila si se abre/cierra Dofus.</summary>
        public void StartWatching() => _watch.Change(0, 2000);
        public void StopWatching() => _watch.Change(Timeout.Infinite, Timeout.Infinite);

        void Watch()
        {
            if (!AutoMode) return;
            var list = GetDofus().ToList();
            int count = list.Count;
            if (count > 0 && !IsActive) Activate(count, list);
            else if (count == 0 && IsActive) Deactivate();
            else if (IsActive && count != _lastCount)   // cambió el nº de cuentas: re-evalúa perfil
            {
                var best = PickProfile(count);
                if (best != ActiveProfile) { Deactivate(); Activate(count, list); }
            }
            _lastCount = count;
        }

        DofusProfile PickProfile(int accounts)
            => Profiles.OrderBy(p => p.MaxAccounts).FirstOrDefault(p => accounts <= p.MaxAccounts) ?? Profiles.Last();

        public void Activate(int accounts, List<Process>? procs = null, DofusProfile? forced = null)
        {
            if (IsActive) return;
            var p = forced ?? PickProfile(accounts);
            ActiveProfile = p;
            Log?.Invoke($"Dofus detectado ({accounts} cuenta/s) → perfil «{p.Name}»");

            if (p.PauseServices) Tweaks.PauseServices();
            if (p.DisableGameBar) Tweaks.DisableGameBar();
            if (p.DoNotDisturb) Tweaks.DoNotDisturb();
            if (p.ForceDiscreteGpu)
            {
                foreach (var path in (procs ?? GetDofus().ToList()).Select(x => { try { return x.MainModule?.FileName; } catch { return null; } })
                                                                    .Where(x => !string.IsNullOrEmpty(x)).Distinct())
                    Tweaks.ForceDiscreteGpu(path!);
            }
            if (p.CleanTemp) Tweaks.CleanTemp();
            if (p.ClearStandbyRam) { Tweaks.ClearStandbyList(); _standby.Change(p.StandbyIntervalSeconds * 1000, p.StandbyIntervalSeconds * 1000); }
            if (p.DynamicPriority) Priority.Start();
            if (p.ArrangeWindows) { Organizer.Columns = p.GridColumns; Organizer.ArrangeGrid(); }

            Network.Start(); Monitor.Start();
            IsActive = true;
            StateChanged?.Invoke(true, accounts);
        }

        public void Deactivate()
        {
            if (!IsActive) return;
            _standby.Change(Timeout.Infinite, Timeout.Infinite);
            Priority.Stop();
            Network.Stop(); Monitor.Stop();
            Tweaks.RestoreAll();
            IsActive = false; ActiveProfile = null;
            Log?.Invoke("Dofus cerrado → todo restaurado");
            StateChanged?.Invoke(false, 0);
        }

        public void Dispose() { Deactivate(); _watch.Dispose(); _standby.Dispose(); Priority.Dispose(); Network.Dispose(); Monitor.Dispose(); }
    }
}
