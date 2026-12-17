# DofusBoost — módulo para LM Game Booster (C# / WPF)

## Instalar en tu proyecto
1. Copia los `.cs` a una carpeta `Dofus/` de tu proyecto.
2. Paquetes NuGet: `System.ServiceProcess.ServiceController`, `System.Management`, `System.Diagnostics.PerformanceCounter`.
3. Habilita `<UseWPF>true</UseWPF>` (ya lo tienes) y pon el manifiesto en **requireAdministrator**
   (necesario para servicios, RAM standby y limpieza de Windows\Temp).

## Uso en MainWindow
```csharp
DofusBooster booster = new();

public MainWindow()
{
    InitializeComponent();
    booster.Log += m => Dispatcher.Invoke(() => LogList.Items.Add(m));
    booster.Monitor.Updated += r => Dispatcher.Invoke(() => { /* r.Cpu, r.Gpu, r.TempC */ });
    booster.Monitor.Alert  += a => Dispatcher.Invoke(() => { /* mostrar alerta */ });
    booster.Network.Updated += s => Dispatcher.Invoke(() => { /* s.Avg, s.Jitter, s.Verdict */ });
    booster.StartWatching();            // modo automático
}

protected override void OnSourceInitialized(EventArgs e)
{
    base.OnSourceInitialized(e);
    booster.Organizer.Register(this);   // atajos globales
}
// Botón DNS:    NetworkTools.FlushDns();
// Activar manual: booster.AutoMode = false; booster.Activate(2);
```

## Atajos
- Ctrl+Alt+→ / ←: siguiente / anterior cuenta
- Ctrl+Alt+G: ordenar cuentas en cuadrícula

## Notas
- Prioridad de fondo = BelowNormal (más seguro que Idle: evita desconexiones). Cambia `Priority.Background` si quieres.
- Temperatura: WMI no funciona en todos los PCs; para algo fiable usa LibreHardwareMonitor y asigna `Monitor.TempProvider`.
- GPU dedicada: Dofus debe reiniciarse una vez para que Windows aplique el cambio.
- Todo lo que se cambia se restaura al cerrar Dofus o al llamar `Deactivate()`.
