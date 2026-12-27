# EPIC+ TV para Windows 1.0

Lanzador de escritorio para **Windows 11 x64**. Abre [PlayLatam](https://playlatam.site/iphone/) en una ventana de WebView2 con perfil móvil y modo de aplicación instalada. Para videos directos compatibles incorpora libVLC en la misma ventana. No requiere emulador de Android.

Proyecto independiente, sin afiliación oficial con EPIC+ TV o PlayLatam. El catálogo y la disponibilidad de cada título dependen del servicio. Usa contenido al que tengas acceso autorizado.

Repositorio: <https://github.com/crisdavi2802/epic-plus-pc> (incluye también la versión para Linux). Descargas: [Releases](https://github.com/crisdavi2802/epic-plus-pc/releases).

## Descargar e instalar en Windows

1. Comprueba los [requisitos del equipo](GUIA.md#requisitos):
   - Windows 11 x64.
   - [Microsoft Edge WebView2 Runtime](https://developer.microsoft.com/microsoft-edge/webview2/) — incluido en Windows 11; en Windows 10 se instala aparte ([instalador directo](https://go.microsoft.com/fwlink/p/?LinkId=2124703)).
   - [VLC de 64 bits](https://www.videolan.org/vlc/download-windows.html) (opción **Windows 64-bit**) — necesario para el reproductor integrado; se busca en `Program Files\VideoLAN\VLC`.
2. Descarga `EpicPlus-1.0-Windows-x64-Setup.exe` desde [Releases](https://github.com/crisdavi2802/epic-plus-pc/releases) y ábrelo.
3. Pulsa **Instalar** y después **Finalizar**.
4. Abre **EPIC+ TV Desktop** desde el menú Inicio o el escritorio.

La instalación es por usuario en `%LOCALAPPDATA%\Programs\EpicPlusTV` y no pide permisos de administrador. Para actualizar, cierra la aplicación antes de ejecutar el instalador. Para quitarla, consulta la [guía de Windows](GUIA.md#desinstalar). Los binarios no tienen firma digital, por lo que SmartScreen puede mostrar un aviso.

## Usar sin instalar

Extrae `EpicPlus-1.0-Windows-x64-Portable.zip` y abre **EpicPlus.exe**. El ZIP ya incluye las bibliotecas de WebView2 (`Microsoft.Web.WebView2.Core.dll`, `Microsoft.Web.WebView2.WinForms.dll` y `WebView2Loader.dll`) y los iconos; mantenlos juntos. Si ya tienes el proyecto completo, abre **playlatam-iphone.cmd** desde esta carpeta. El lanzador usa el ejecutable de dist/portable y lo compila si falta.

## Contenido

| Ruta | Función |
|---|---|
| [src/](src/) | Código C# de la ventana y el reproductor, metadatos y scripts de navegación y preferencias. |
| [installer/](installer/) | Código y receta de empaquetado del instalador. |
| [assets/](assets/) | Iconos de Windows, imagen del instalador y generador del ICO. |
| [dist/](dist/) | Instalador EXE, paquete ZIP y aplicación portable para x64 con las bibliotecas de WebView2. |
| [tests/](tests/) | Pruebas de instalación, interfaz, reproducción local y preferencias. |
| [GUIA.md](GUIA.md) | Guía técnica: requisitos, arquitectura, compilación, pruebas y desinstalación. |
| [build-all.cmd](build-all.cmd) | Compila la aplicación y genera ambos paquetes. |
| [playlatam-iphone.cmd](playlatam-iphone.cmd) | Abre la aplicación desde el proyecto. |

## Compilar

Desde esta carpeta (`windows/` en el repositorio), abre PowerShell y ejecuta lo siguiente.

```powershell
.\build-all.cmd --auto
```

También puedes hacer doble clic en **build-all.cmd**. Necesitas .NET Framework 4.8 (compilador `csc.exe` de 64 bits) y las bibliotecas WebView2 x64. La [guía técnica](GUIA.md#configurar-webview2) explica cómo obtenerlas del paquete NuGet oficial `Microsoft.Web.WebView2` o de una instalación de Office con Power Query, y cómo indicarlas con `EPIC_WEBVIEW2_DIR`. La compilación copia esas bibliotecas a `dist/portable` y las incrusta en el instalador, de modo que los paquetes finales no dependen de Office.

El flujo de GitHub Actions [.github/workflows/build-windows.yml](../.github/workflows/build-windows.yml) hace lo mismo en `windows-latest` y adjunta el instalador, el ZIP y sus sumas SHA-256 a la Release cuando se publica un tag `v*`.

## Controles

| Tecla | Acción |
|---|---|
| Esc | Volver desde el reproductor, la ficha o la pestaña actual. |
| F11 | Alternar pantalla completa. |
| Espacio | Pausar o continuar en el reproductor integrado. |
| ← / → | Retroceder o avanzar diez segundos si la fuente admite saltos. |
| F2 | Consultar compatibilidad HEVC. |
| F5 | Volver a cargar la página. |
| F6 | Consultar o desactivar la precarga y borrar los contadores. |
| F9 | Reintentar un video directo compatible en VLC. |

## Verificación

Ejecuta **tests/verify.ps1** desde PowerShell para comprobar la instalación aislada, los accesos directos y el reproductor. Los [resultados locales](tests/Resultados.txt) corresponden al paquete Windows x64. La prueba de contenido remoto (`--red`) requiere una conexión al servicio y no forma parte de `verify.ps1`.
