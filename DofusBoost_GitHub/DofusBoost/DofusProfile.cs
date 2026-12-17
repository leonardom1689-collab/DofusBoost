using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace LMGameBooster.Dofus
{
    public class DofusProfile
    {
        public string Name { get; set; } = "1 cuenta";
        public int MaxAccounts { get; set; } = 1;            // el perfil se elige según nº de cuentas abiertas
        public bool DynamicPriority { get; set; } = true;
        public bool PauseServices { get; set; } = true;       // SysMain, WSearch, DiagTrack
        public bool ClearStandbyRam { get; set; } = true;
        public bool CleanTemp { get; set; } = true;
        public bool DisableGameBar { get; set; } = true;
        public bool DoNotDisturb { get; set; } = true;
        public bool ForceDiscreteGpu { get; set; } = true;
        public bool ArrangeWindows { get; set; } = false;
        public int GridColumns { get; set; } = 2;
        public int StandbyIntervalSeconds { get; set; } = 120;

        public static List<DofusProfile> Defaults() => new()
        {
            new DofusProfile { Name = "1 cuenta",  MaxAccounts = 1, DynamicPriority = false, ArrangeWindows = false },
            new DofusProfile { Name = "2-4 cuentas", MaxAccounts = 4, ArrangeWindows = true, GridColumns = 2 },
            new DofusProfile { Name = "5-8 cuentas", MaxAccounts = 8, ArrangeWindows = true, GridColumns = 4, StandbyIntervalSeconds = 60 },
        };

        static string PathFile => System.IO.Path.Combine(
            System.Environment.GetFolderPath(System.Environment.SpecialFolder.ApplicationData),
            "LMGameBooster", "dofus_profiles.json");

        public static List<DofusProfile> Load()
        {
            try
            {
                if (File.Exists(PathFile))
                    return JsonSerializer.Deserialize<List<DofusProfile>>(File.ReadAllText(PathFile)) ?? Defaults();
            }
            catch { }
            var d = Defaults(); Save(d); return d;
        }

        public static void Save(List<DofusProfile> list)
        {
            Directory.CreateDirectory(System.IO.Path.GetDirectoryName(PathFile)!);
            File.WriteAllText(PathFile, JsonSerializer.Serialize(list, new JsonSerializerOptions { WriteIndented = true }));
        }
    }
}
