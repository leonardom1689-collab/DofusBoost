# Selector de idioma (ES/EN) y de colores

Copia la carpeta `Appearance/` a tu proyecto (namespace LMGameBooster.Appearance).

## 1) Arranque (App.xaml.cs)
```csharp
protected override void OnStartup(StartupEventArgs e)
{
    base.OnStartup(e);
    var s = AppSettings.Load();
    LanguageManager.Apply(s.Language);
    ThemeManager.Apply(s.Theme);
    new MainWindow(s).Show();
}
```

## 2) Panel en Configuración
```csharp
SettingsHost.Content = new AppearancePanel(settings);   // dentro de tu pestaña Configuración
```

## 3) Usar en tus ventanas (importante)
Para que los colores y textos cambien en vivo, en tu XAML usa DynamicResource en vez de valores fijos:
```xml
<Window Background="{DynamicResource BackgroundBrush}">
<Border Background="{DynamicResource SurfaceBrush}" BorderBrush="{DynamicResource BorderBrush}">
<Button Background="{DynamicResource AccentBrush}" Foreground="{DynamicResource AccentTextBrush}"
        Content="{DynamicResource Str_Activate}"/>
<TextBlock Foreground="{DynamicResource TextMutedBrush}" Text="{DynamicResource Str_Ping}"/>
```
Todo color fijo tipo `#2F80ED` en tus estilos actuales hay que cambiarlo por `{DynamicResource AccentBrush}`.

En código (mensajes, logs): `LanguageManager.T("Activate")`.

## Colores
verde, azul, morado, rojo, amarillo, naranja, rosa, blanco (tema claro), dorado, plateado.
Texto de botones se ajusta solo (negro sobre amarillo/dorado/plateado). Se guarda en %AppData%\LMGameBooster\settings.json.
