# DofusBoost — aplicación independiente para Windows

## Crear tu EXE desde GitHub

1. Crea un repositorio llamado `DofusBoost` en https://github.com/new (puede ser **Private**).
2. Descomprime este ZIP en tu PC.
3. En el repositorio pulsa **Add file → Upload files**.
4. Entra en la carpeta `DofusBoost` descomprimida y arrastra TODO su contenido (incluida la carpeta oculta `.github`) al área de GitHub. Si no ves `.github`, activa en el Explorador de Windows **Ver → Mostrar → Elementos ocultos**.
5. Pulsa **Commit changes**.
6. Abre la pestaña **Actions**. Espera a que termine el flujo **Crear EXE de DofusBoost** con un visto verde.
7. Abre esa ejecución y, abajo en **Artifacts**, descarga `DofusBoost-Windows-x64`.
8. Descomprime el ZIP descargado y ejecuta `DofusBoost.exe`.

El EXE se publica para Windows de 64 bits e incluye el runtime de .NET, así que no necesitas instalar .NET por separado.

## Importante
- Esta aplicación es independiente de LM Game Booster.
- Algunas funciones de optimización de Windows pueden requerir ejecutar como administrador. La aplicación inicia normalmente sin forzar elevación.
- Haz pruebas con las opciones activadas de una en una. El comportamiento de prioridad, servicios y limpieza de RAM depende del equipo.
