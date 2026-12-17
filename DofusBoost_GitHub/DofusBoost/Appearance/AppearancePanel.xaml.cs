using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace LMGameBooster.Appearance
{
    public partial class AppearancePanel : UserControl
    {
        readonly AppSettings _settings;

        public AppearancePanel(AppSettings settings)
        {
            InitializeComponent();
            _settings = settings;
            (settings.Language == "en" ? RbEn : RbEs).IsChecked = true;
            BuildSwatches();
            LanguageManager.LanguageChanged += _ => BuildSwatches();   // refresca los nombres de los colores
        }

        void Lang_Checked(object s, RoutedEventArgs e)
        {
            if (_settings == null) return;
            var lang = (string)((RadioButton)s).Tag;
            _settings.Language = lang; _settings.Save();
            LanguageManager.Apply(lang);
        }

        void BuildSwatches()
        {
            Swatches.Children.Clear();
            foreach (var t in ThemeManager.All)
            {
                var b = new Button
                {
                    Width = 44, Height = 44, Margin = new Thickness(0, 0, 12, 12), Cursor = System.Windows.Input.Cursors.Hand,
                    ToolTip = LanguageManager.ThemeName(t), Tag = t.Key,
                    Background = new SolidColorBrush(t.Light ? Colors.White : t.Accent),
                    BorderBrush = t.Key == ThemeManager.Current ? (Brush)FindResource("TextBrush") : new SolidColorBrush(Color.FromArgb(60, 128, 128, 128)),
                    BorderThickness = new Thickness(t.Key == ThemeManager.Current ? 3 : 1),
                    Template = RoundTemplate()
                };
                b.Click += (_, __) => { _settings.Theme = t.Key; _settings.Save(); ThemeManager.Apply(t.Key); BuildSwatches(); };
                Swatches.Children.Add(b);
            }
        }

        static ControlTemplate RoundTemplate()
        {
            var tpl = new ControlTemplate(typeof(Button));
            var f = new FrameworkElementFactory(typeof(System.Windows.Shapes.Ellipse));
            f.SetBinding(System.Windows.Shapes.Shape.FillProperty, new System.Windows.Data.Binding("Background") { RelativeSource = System.Windows.Data.RelativeSource.TemplatedParent });
            f.SetBinding(System.Windows.Shapes.Shape.StrokeProperty, new System.Windows.Data.Binding("BorderBrush") { RelativeSource = System.Windows.Data.RelativeSource.TemplatedParent });
            f.SetBinding(System.Windows.Shapes.Shape.StrokeThicknessProperty, new System.Windows.Data.Binding("BorderThickness.Left") { RelativeSource = System.Windows.Data.RelativeSource.TemplatedParent });
            tpl.VisualTree = f;
            return tpl;
        }
    }
}
