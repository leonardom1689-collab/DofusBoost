using System;
using System.Collections.Generic;
using System.Windows;

namespace LMGameBooster.Appearance
{
    /// <summary>
    /// Idioma ES/EN en vivo. En XAML:  Content="{DynamicResource Str_Home}"
    /// En código:  LanguageManager.T("Home")
    /// </summary>
    public static class LanguageManager
    {
        public static string Current { get; private set; } = "es";
        public static event Action<string>? LanguageChanged;

        static readonly Dictionary<string, (string es, string en)> S = new()
        {
            // Menú
            ["Home"] = ("Inicio", "Home"), ["GameBooster"] = ("Game Booster", "Game Booster"),
            ["WindowsBooster"] = ("Windows Booster", "Windows Booster"), ["TaskBooster"] = ("Task Booster", "Task Booster"),
            ["CpuOptimizer"] = ("Optimizador de CPU", "CPU Optimizer"), ["RamCleaner"] = ("Limpiador de RAM", "RAM Cleaner"),
            ["GpuMonitor"] = ("Monitor de GPU", "GPU Monitor"), ["PowerModes"] = ("Modos de energía", "Power Modes"),
            ["NetworkBooster"] = ("Optimizador de red", "Network Booster"), ["StartupManager"] = ("Programas de inicio", "Startup Manager"),
            ["ProcessManager"] = ("Administrador de procesos", "Process Manager"), ["Settings"] = ("Configuración", "Settings"),
            // Configuración
            ["Language"] = ("Idioma", "Language"), ["Theme"] = ("Tema de color", "Color theme"),
            ["Appearance"] = ("Apariencia", "Appearance"),
            // Dofus
            ["Dofus"] = ("Dofus", "Dofus"), ["DofusMode"] = ("Modo Dofus", "Dofus Mode"),
            ["Activate"] = ("Activar", "Activate"), ["Deactivate"] = ("Desactivar", "Deactivate"), ["Restore"] = ("Restaurar", "Restore"),
            ["AutoMode"] = ("Modo automático", "Auto mode"), ["DynamicPriority"] = ("Prioridad dinámica por ventana", "Dynamic window priority"),
            ["DiscreteGpu"] = ("Usar GPU dedicada", "Use dedicated GPU"), ["PauseServices"] = ("Pausar servicios de Windows", "Pause Windows services"),
            ["ClearStandby"] = ("Limpiar RAM en espera", "Clear standby RAM"), ["CleanTemp"] = ("Borrar temporales y caché", "Clean temp files and cache"),
            ["DisableGameBar"] = ("Desactivar Xbox Game Bar", "Disable Xbox Game Bar"), ["DoNotDisturb"] = ("No molestar", "Do not disturb"),
            ["ArrangeWindows"] = ("Ordenar ventanas", "Arrange windows"), ["Profiles"] = ("Perfiles", "Profiles"),
            ["Accounts"] = ("Cuentas", "Accounts"), ["Ping"] = ("Ping", "Ping"), ["FlushDns"] = ("Limpiar DNS", "Flush DNS"),
            ["Temperature"] = ("Temperatura", "Temperature"), ["Cpu"] = ("CPU", "CPU"), ["Gpu"] = ("GPU", "GPU"),
            ["Active"] = ("Activo", "Active"), ["Inactive"] = ("Inactivo", "Inactive"),
            ["HotAlert"] = ("Temperatura alta", "High temperature"),
        };

        public static string T(string key) => S.TryGetValue(key, out var v) ? (Current == "en" ? v.en : v.es) : key;

        public static void Apply(string lang)
        {
            Current = lang == "en" ? "en" : "es";
            var r = Application.Current.Resources;
            foreach (var kv in S) r["Str_" + kv.Key] = Current == "en" ? kv.Value.en : kv.Value.es;
            LanguageChanged?.Invoke(Current);
        }

        /// <summary>Nombre de color en el idioma actual.</summary>
        public static string ThemeName(ThemeDef t) => Current == "en" ? t.NameEn : t.NameEs;
    }
}
