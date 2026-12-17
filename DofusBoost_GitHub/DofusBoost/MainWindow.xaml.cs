using System;
using System.Linq;
using System.Windows;
using System.Windows.Threading;
using LMGameBooster.Dofus;

namespace LMGameBooster;
public partial class MainWindow : Window
{
    private readonly DofusBooster _booster = new();
    private readonly DispatcherTimer _uiTimer = new() { Interval = TimeSpan.FromSeconds(1) };

    public MainWindow()
    {
        InitializeComponent();
        _booster.Log += message => Dispatcher.Invoke(() => AddLog(message));
        _booster.StateChanged += (active, count) => Dispatcher.Invoke(() =>
        {
            StatusText.Text = active ? "OPTIMIZANDO" : "ESPERANDO DOFUS";
            StatusText.Foreground = active ? System.Windows.Media.Brushes.LightGreen : (System.Windows.Media.Brush)FindResource("Muted");
            AccountsText.Text = count.ToString();
        });
        _booster.Monitor.Updated += reading => Dispatcher.Invoke(() =>
        {
            CpuText.Text = $"{reading.Cpu:F0}%";
            GpuText.Text = $"{reading.Gpu:F0}% / {(reading.TempC.HasValue ? reading.TempC.Value.ToString("F0") + " °C" : "N/D")}";
        });
        _booster.Monitor.Alert += message => Dispatcher.Invoke(() => AddLog(message));
        _booster.Network.Updated += stats => Dispatcher.Invoke(() =>
            NetworkText.Text = $"Red: {stats.Last} ms • promedio {stats.Avg:F0} ms • jitter {stats.Jitter:F0} ms • pérdida {stats.LossPercent:F0}% — {stats.Verdict}");
        _uiTimer.Tick += (_, _) => AccountsText.Text = _booster.GetDofus().Count().ToString();
        _uiTimer.Start();
        ApplyOptions();
        _booster.StartWatching();
        AddLog("DofusBoost iniciado. Esperando que abras Dofus.");
        AddLog("Si alguna optimización requiere permisos, ejecuta la aplicación como administrador.");
    }

    private void ApplyOptions()
    {
        var profile = _booster.Profiles.FirstOrDefault() ?? new DofusProfile();
        profile.DynamicPriority = PriorityCheck.IsChecked == true;
        profile.PauseServices = ServicesCheck.IsChecked == true;
        profile.ClearStandbyRam = RamCheck.IsChecked == true;
        profile.CleanTemp = TempCheck.IsChecked == true;
        profile.DisableGameBar = GameBarCheck.IsChecked == true;
        profile.DoNotDisturb = DndCheck.IsChecked == true;
        profile.ForceDiscreteGpu = GpuCheck.IsChecked == true;
        profile.ArrangeWindows = ArrangeCheck.IsChecked == true;
        _booster.Profiles = new() { profile };
        DofusProfile.Save(_booster.Profiles);
    }

    private void AutoCheck_Changed(object sender, RoutedEventArgs e)
    {
        if (_booster == null) return;
        _booster.AutoMode = AutoCheck.IsChecked == true;
        if (_booster.AutoMode) _booster.StartWatching(); else _booster.StopWatching();
    }
    private void Activate_Click(object sender, RoutedEventArgs e)
    {
        ApplyOptions();
        var count = _booster.GetDofus().Count();
        if (count == 0) { AddLog("No se detectó Dofus. Abre el juego primero."); return; }
        _booster.Activate(count);
    }
    private void Restore_Click(object sender, RoutedEventArgs e) => _booster.Deactivate();
    private void FlushDns_Click(object sender, RoutedEventArgs e) => AddLog(NetworkTools.FlushDns() ? "Caché DNS limpiada." : "No se pudo limpiar DNS. Prueba como administrador.");
    private void AddLog(string message)
    {
        LogList.Items.Insert(0, $"[{DateTime.Now:HH:mm:ss}] {message}");
        while (LogList.Items.Count > 250) LogList.Items.RemoveAt(LogList.Items.Count - 1);
    }
    protected override void OnSourceInitialized(EventArgs e)
    {
        base.OnSourceInitialized(e);
        _booster.Organizer.Register(this);
    }
    protected override void OnClosed(EventArgs e)
    {
        _uiTimer.Stop();
        try { _booster.Organizer.Unregister(); } catch { }
        _booster.Dispose();
        base.OnClosed(e);
    }
}
