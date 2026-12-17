using System;
using System.IO;
using System.Text.Json;

namespace LMGameBooster.Appearance
{
    public class AppSettings
    {
        public string Language { get; set; } = "es";     // "es" | "en"
        public string Theme { get; set; } = "azul";      // clave de ThemeManager.All

        static string PathFile => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "LMGameBooster", "settings.json");

        public static AppSettings Load()
        {
            try { if (File.Exists(PathFile)) return JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(PathFile)) ?? new(); }
            catch { }
            return new();
        }

        public void Save()
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(PathFile)!);
                File.WriteAllText(PathFile, JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true }));
            }
            catch { }
        }
    }
}
