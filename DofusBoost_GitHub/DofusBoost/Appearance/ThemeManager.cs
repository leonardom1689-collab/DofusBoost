using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Media;

namespace LMGameBooster.Appearance
{
    public record ThemeDef(string Key, string NameEs, string NameEn, Color Accent, bool Light = false);

    /// <summary>
    /// Cambia los colores de toda la app en vivo. Funciona con DynamicResource:
    /// AccentBrush, AccentHoverBrush, AccentTextBrush, BackgroundBrush, SurfaceBrush, TextBrush, TextMutedBrush, BorderBrush
    /// (y los Color: AccentColor, BackgroundColor, SurfaceColor)
    /// </summary>
    public static class ThemeManager
    {
        public static readonly IReadOnlyList<ThemeDef> All = new List<ThemeDef>
        {
            new("verde",    "Verde",    "Green",  Hex("#22C55E")),
            new("azul",     "Azul",     "Blue",   Hex("#2F80ED")),
            new("morado",   "Morado",   "Purple", Hex("#8B5CF6")),
            new("rojo",     "Rojo",     "Red",    Hex("#EF4444")),
            new("amarillo", "Amarillo", "Yellow", Hex("#FACC15")),
            new("naranja",  "Naranja",  "Orange", Hex("#F97316")),
            new("rosa",     "Rosa",     "Pink",   Hex("#EC4899")),
            new("blanco",   "Blanco",   "White",  Hex("#4F6BED"), Light: true),   // tema claro
            new("dorado",   "Dorado",   "Gold",   Hex("#D4AF37")),
            new("plateado", "Plateado", "Silver", Hex("#C0C7D0")),
        };

        public static string Current { get; private set; } = "azul";
        public static event Action<string>? ThemeChanged;

        static Color Hex(string h) => (Color)ColorConverter.ConvertFromString(h);

        static Color Blend(Color a, Color b, double t) => Color.FromRgb(
            (byte)(a.R + (b.R - a.R) * t), (byte)(a.G + (b.G - a.G) * t), (byte)(a.B + (b.B - a.B) * t));

        static double Luma(Color c) => (0.299 * c.R + 0.587 * c.G + 0.114 * c.B) / 255.0;

        public static void Apply(string key)
        {
            var t = All.FirstOrDefault(x => x.Key == key) ?? All[1];
            Current = t.Key;

            Color bg, surface, text, muted, border;
            if (t.Light)
            {
                bg = Hex("#F3F5FA"); surface = Hex("#FFFFFF"); text = Hex("#1A1D26"); muted = Hex("#6B7280"); border = Hex("#D9DEE8");
            }
            else
            {   // fondo oscuro con un toque del color elegido
                bg      = Blend(Hex("#0D0F14"), t.Accent, 0.06);
                surface = Blend(Hex("#161A22"), t.Accent, 0.08);
                border  = Blend(Hex("#262B36"), t.Accent, 0.18);
                text = Hex("#E8EAF0"); muted = Hex("#8B93A5");
            }
            var hover = t.Light ? Blend(t.Accent, Colors.Black, 0.15) : Blend(t.Accent, Colors.White, 0.2);
            var onAccent = Luma(t.Accent) > 0.6 ? Hex("#0D0F14") : Colors.White;   // texto legible sobre botones (amarillo, plata, dorado)

            var r = Application.Current.Resources;
            Set(r, "Accent", t.Accent); Set(r, "Background", bg); Set(r, "Surface", surface);
            r["AccentHoverBrush"] = new SolidColorBrush(hover);
            r["AccentTextBrush"] = new SolidColorBrush(onAccent);
            r["TextBrush"] = new SolidColorBrush(text);
            r["TextMutedBrush"] = new SolidColorBrush(muted);
            r["BorderBrush"] = new SolidColorBrush(border);

            ThemeChanged?.Invoke(t.Key);
        }

        static void Set(ResourceDictionary r, string name, Color c)
        {
            r[name + "Color"] = c;
            r[name + "Brush"] = new SolidColorBrush(c);
        }
    }
}
