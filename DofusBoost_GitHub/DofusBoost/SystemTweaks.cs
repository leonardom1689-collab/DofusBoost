using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.ServiceProcess;
using Microsoft.Win32;

namespace LMGameBooster.Dofus
{
    /// <summary>Cambios temporales del sistema. Todo lo que se cambia se guarda para poder restaurarlo.</summary>
    public class SystemTweaks
    {
        readonly Stack<Action> _undo = new();
        public event Action<string>? Log;
        void L(string m) => Log?.Invoke(m);

        // ---------- Servicios ----------
        public void PauseServices(params string[] names)
        {
            foreach (var n in names.Length > 0 ? names : new[] { "SysMain", "WSearch", "DiagTrack" })
            {
                try
                {
                    var sc = new ServiceController(n);
                    if (sc.Status != ServiceControllerStatus.Running) continue;
                    sc.Stop();
                    sc.WaitForStatus(ServiceControllerStatus.Stopped, TimeSpan.FromSeconds(8));
                    _undo.Push(() => { try { var s = new ServiceController(n); s.Start(); } catch { } });
                    L($"Servicio pausado: {n}");
                }
                catch (Exception e) { L($"No se pudo pausar {n}: {e.Message}"); }
            }
        }

        // ---------- Registro con respaldo ----------
        void SetDword(string subKey, string name, int value)
        {
            using var k = Registry.CurrentUser.CreateSubKey(subKey, true);
            var old = k.GetValue(name);
            k.SetValue(name, value, RegistryValueKind.DWord);
            _undo.Push(() =>
            {
                using var kk = Registry.CurrentUser.CreateSubKey(subKey, true);
                if (old == null) kk.DeleteValue(name, false); else kk.SetValue(name, old, RegistryValueKind.DWord);
            });
        }

        public void DisableGameBar()
        {
            try
            {
                SetDword(@"System\GameConfigStore", "GameDVR_Enabled", 0);
                SetDword(@"Software\Microsoft\Windows\CurrentVersion\GameDVR", "AppCaptureEnabled", 0);
                SetDword(@"Software\Microsoft\GameBar", "UseNexusForGameBarEnabled", 0);
                L("Xbox Game Bar y grabación en segundo plano desactivadas");
            }
            catch (Exception e) { L("Game Bar: " + e.Message); }
        }

        public void DoNotDisturb()
        {
            try
            {
                SetDword(@"Software\Microsoft\Windows\CurrentVersion\PushNotifications", "ToastEnabled", 0);
                L("Notificaciones silenciadas (No molestar)");
            }
            catch (Exception e) { L("No molestar: " + e.Message); }
        }

        /// <summary>Fuerza la GPU de alto rendimiento para un .exe (Configuración de gráficos de Windows).</summary>
        public void ForceDiscreteGpu(string exePath)
        {
            if (string.IsNullOrEmpty(exePath)) return;
            try
            {
                const string key = @"Software\Microsoft\DirectX\UserGpuPreferences";
                using var k = Registry.CurrentUser.CreateSubKey(key, true);
                var old = k.GetValue(exePath) as string;
                k.SetValue(exePath, "GpuPreference=2;", RegistryValueKind.String);
                _undo.Push(() =>
                {
                    using var kk = Registry.CurrentUser.CreateSubKey(key, true);
                    if (old == null) kk.DeleteValue(exePath, false); else kk.SetValue(exePath, old);
                });
                L("GPU dedicada asignada a " + Path.GetFileName(exePath) + " (reinicia Dofus para que aplique)");
            }
            catch (Exception e) { L("GPU: " + e.Message); }
        }

        // ---------- RAM: lista standby ----------
        public bool ClearStandbyList()
        {
            try
            {
                if (!Native.OpenProcessToken(Native.GetCurrentProcess(), 0x28, out var tok)) return false;
                Native.LookupPrivilegeValue(null, "SeProfileSingleProcessPrivilege", out long luid);
                var tp = new Native.TOKEN_PRIV { Count = 1, Luid = luid, Attr = 2 };
                Native.AdjustTokenPrivileges(tok, false, ref tp, 0, IntPtr.Zero, IntPtr.Zero);
                IntPtr p = Marshal.AllocHGlobal(4);
                try
                {
                    Marshal.WriteInt32(p, 4); // MemoryPurgeStandbyList
                    return Native.NtSetSystemInformation(80, p, 4) == 0; // SystemMemoryListInformation
                }
                finally { Marshal.FreeHGlobal(p); }
            }
            catch { return false; }
        }

        // ---------- Temporales y caché ----------
        public long CleanTemp(bool includeLauncherCache = true)
        {
            long freed = 0;
            var dirs = new List<string> { Path.GetTempPath(), @"C:\Windows\Temp" };
            if (includeLauncherCache)
            {
                // Launcher de Ankama ("zaap"): solo carpetas de caché, nunca la configuración ni las cuentas
                var zaap = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "zaap");
                foreach (var sub in new[] { "Cache", "Code Cache", "GPUCache" }) dirs.Add(Path.Combine(zaap, sub));
            }
            foreach (var d in dirs) freed += DeleteContents(d);
            L($"Temporales limpiados: {freed / 1024 / 1024} MB");
            return freed;
        }

        static long DeleteContents(string dir)
        {
            long total = 0;
            if (!Directory.Exists(dir)) return 0;
            foreach (var f in Directory.EnumerateFiles(dir, "*", SearchOption.AllDirectories))
            {
                try { var fi = new FileInfo(f); long s = fi.Length; fi.Delete(); total += s; } catch { }
            }
            foreach (var sd in Directory.EnumerateDirectories(dir))
                try { Directory.Delete(sd, true); } catch { }
            return total;
        }

        // ---------- Restaurar ----------
        public void RestoreAll()
        {
            while (_undo.Count > 0) { try { _undo.Pop()(); } catch { } }
            L("Ajustes originales restaurados");
        }
    }
}
