# Guía técnica · EPIC+ TV 1.0 para Windows x64

Esta carpeta contiene la versión para Windows del repositorio [epic-plus-pc](https://github.com/crisdavi2802/epic-plus-pc). En el repositorio vive dentro de `windows/`; los comandos de esta guía se ejecutan desde esa carpeta.

## Requisitos

| Componente | Uso |
|---|---|
| Windows 11 x64 | Sistema operativo objetivo. |
| .NET Framework 4.8 | WinForms y compilador de C# de 64 bits. Solo se necesita para compilar. |
| [Microsoft Edge WebView2 Runtime](https://developer.microsoft.com/microsoft-edge/webview2/) | Motor de navegación de Windows. Incluido en Windows 11; en Windows 10 se instala aparte con el [instalador directo](https://go.microsoft.com/fwlink/p/?LinkId=2124703). |
| Bibliotecas WebView2 x64 | Integración de WebView2 con .NET Framework. Se incluyen en `dist/portable` y en el instalador; solo hay que aportarlas al compilar. |
| [VLC de 64 bits](https://www.videolan.org/vlc/download-windows.html) | Video integrado mediante libVLC y sus complementos (opción **Windows 64-bit** en la descarga). Se busca bajo Program Files, en VideoLAN/VLC. |
| PowerShell y tar.exe | Pruebas, generación de recursos y empaquetado. |
| Node.js | Opcional para probar la lógica de preferencias. |

El instalador contiene la aplicación, sus recursos gráficos y las bibliotecas WebView2 x64 (versión 1.0.2365.46). No instala dependencias externas como VLC ni el WebView2 Runtime. El modo portable usa los mismos componentes. Los binarios no tienen firma digital.

### Configurar WebView2

La compilación busca `Microsoft.Web.WebView2.Core.dll`, `Microsoft.Web.WebView2.WinForms.dll` y `WebView2Loader.dll` en la misma carpeta. Se verificó la combinación x64 1.0.2365.46 del paquete NuGet oficial `Microsoft.Web.WebView2`, disponible también con Power Query de Office16. La ubicación predeterminada usa una variable del sistema.

```text
%ProgramFiles%\Microsoft Office\root\Office16\ADDINS\Microsoft Power Query for Excel Integrated\bin
```

Si no tienes esa carpeta, descarga las bibliotecas del paquete NuGet oficial y déjalas en una carpeta local:

```powershell
$v = '1.0.2365.46'
$dir = Join-Path $PWD 'dependencias\WebView2'
$tmp = Join-Path $PWD 'dependencias\nuget'
New-Item -ItemType Directory -Force $dir, $tmp | Out-Null
Invoke-WebRequest "https://api.nuget.org/v3-flatcontainer/microsoft.web.webview2/$v/microsoft.web.webview2.$v.nupkg" -OutFile "$tmp\wv2.zip"
Expand-Archive "$tmp\wv2.zip" $tmp -Force
Copy-Item "$tmp\lib\net45\Microsoft.Web.WebView2.Core.dll", "$tmp\lib\net45\Microsoft.Web.WebView2.WinForms.dll", "$tmp\runtimes\win-x64\native\WebView2Loader.dll" $dir
$env:EPIC_WEBVIEW2_DIR = (Resolve-Path $dir).Path
.\build-all.cmd --auto
.\playlatam-iphone.cmd
```

La licencia de redistribución de esas bibliotecas está en [THIRD-PARTY-NOTICES.txt](THIRD-PARTY-NOTICES.txt).

Si las tres bibliotecas se encuentran en otra ubicación, establece **EPIC_WEBVIEW2_DIR** en las variables de entorno de Windows para el usuario que compila y ejecuta la aplicación. Debe apuntar a la carpeta de las bibliotecas, no a un archivo DLL. Abre una nueva sesión de PowerShell después del cambio. Para una sesión temporal:

```powershell
$env:EPIC_WEBVIEW2_DIR = (Resolve-Path .\dependencias\WebView2).Path
.\build-all.cmd --auto
.\playlatam-iphone.cmd
```

La carpeta del ejemplo es opcional y debe existir antes de ejecutar el bloque. Al ejecutar, la aplicación busca las bibliotecas en este orden: la carpeta de la aplicación (las DLL incluidas en el paquete), `EPIC_WEBVIEW2_DIR` y la carpeta de Power Query de Office. Por eso los paquetes generados funcionan sin Office ni variables de entorno.

## Arquitectura

- **src/PlayLatam.cs** crea la ventana WinForms, inicializa el perfil persistente de WebView2 y controla la navegación. La página principal es https://playlatam.site/iphone/ y el botón alternativo permite probar https://epictvparaiphone.top/iphone/.
- **Perfil web.** La aplicación utiliza Chromium con identificación de iPhone, indicadores móviles, cinco puntos táctiles simulados y modo standalone. El ancho se adapta a la ventana de Windows. Esto no instala iOS ni añade compatibilidad de video al navegador.
- **src/atras.js** registra hasta 60 cambios de pestaña por documento. Esc da prioridad a los paneles, al reproductor y a la ficha. El historial de pestañas se reinicia al recargar.
- **src/preferencia.js** controla las preferencias y la precarga. El compilador incorpora ambos scripts JS en el ejecutable. Para cambiar su comportamiento, edita el JS y recompila.
- **src/Cine.cs** usa libVLC en un control de la ventana. El código pausa el video web cuando encuentra una dirección HTTPS directa compatible y conserva la vista para volver al cerrar el reproductor. Comprueba la duración y la capacidad de desplazamiento antes de realizar saltos. Los segmentos HLS pueden limitar la precisión.
- **src/Version.cs** declara la versión comercial 1.0 y la versión de archivo 1.0.0.0 para ambos binarios.
- **installer/SetupEpic.cs** instala EpicPlus.exe, EpicPlus.ico, epic.svg y las tres bibliotecas WebView2 x64. Crea accesos EPIC+ TV Desktop en Inicio y Escritorio con el icono del ejecutable. La ventana de instalación usa logo-setup.png.
- **installer/package.cmd** incrusta la aplicación, las bibliotecas, los iconos y el logo en el instalador, y genera el ZIP portable con `tar.exe`.

El catálogo puede aparecer aunque el navegador no reconozca H.265. El reproductor integrado acepta direcciones HTTPS directas compatibles. No transfiere cookies ni cabeceras de sesión. Las direcciones blob, los permisos del servicio y las restricciones de cada fuente pueden impedir la reproducción externa.

## Compilar y empaquetar

Cierra las aplicaciones abiertas desde dist antes de recompilar. Desde la raíz de la carpeta Windows en PowerShell:

```powershell
.\build-all.cmd --auto
if ($LASTEXITCODE -ne 0) { throw 'No se completó la compilación' }
.\tests\verify.ps1
```

build-all.cmd comprueba las dependencias, ejecuta csc.exe de Framework64 y coloca los archivos en dist/portable (incluidas las tres DLL de WebView2). Luego llama a installer/package.cmd para generar el instalador y el ZIP. Si solo se modificó el instalador y dist/portable ya está compilado, se puede ejecutar **.\installer\package.cmd**.

Para modificar el icono, edita assets/epic.svg, ejecuta CrearIcono.ps1 desde assets y actualiza logo-setup.png. El siguiente bloque toma la imagen de 256 píxeles del ICO que genera el script.

```powershell
Push-Location .\assets
.\CrearIcono.ps1
$b = [IO.File]::ReadAllBytes((Resolve-Path .\EpicPlus.ico).Path)
$i = 6 + 16 * ([BitConverter]::ToUInt16($b,4) - 1)
$offset = [BitConverter]::ToInt32($b,$i + 12)
$size = [BitConverter]::ToInt32($b,$i + 8)
[IO.File]::WriteAllBytes((Join-Path $PWD 'logo-setup.png'), $b[$offset..($offset+$size-1)])
Pop-Location
.\build-all.cmd --auto
```

### Publicar una release (GitHub)

El flujo [.github/workflows/build-windows.yml](../.github/workflows/build-windows.yml) se ejecuta al publicar un tag `v*` o a mano desde la pestaña Actions. Descarga las bibliotecas WebView2 de NuGet, compila con `build-all.cmd --auto`, pasa las pruebas locales e instala VLC para las pruebas del reproductor. Después publica `EpicPlus-1.0-Windows-x64-Setup.exe`, `EpicPlus-1.0-Windows-x64-Portable.zip` y `SHA256SUMS.txt` en la Release del tag (la crea si no existe). Para lanzarlo:

```bash
git tag v1.0.0-windows
git push origin v1.0.0-windows
```

Los archivos de `dist/` también se pueden subir a mano a cualquier Release con `gh release upload <tag> dist/EpicPlus-1.0-Windows-x64-Setup.exe dist/EpicPlus-1.0-Windows-x64-Portable.zip`.

## Pruebas

El verificador crea una carpeta aislada en tests, instala dos veces, comprueba los accesos y compara los archivos extraídos (aplicación, iconos y bibliotecas WebView2) con dist/portable. Luego usa los videos sintéticos incluidos para verificar saltos, barra, pantalla completa y retorno a la vista principal. Si Node.js está disponible, prueba también el ahorro de datos y las preferencias.

| Modo | Qué comprueba |
|---|---|
| Instalador con --test | Ventana, botón de instalación, archivos y accesos en una carpeta de ensayo. |
| EpicPlus.exe --test | Interfaz local, perfil móvil y regreso con Esc. |
| EpicPlus.exe --cine | Video MP4 y lista HLS. Requiere los archivos saltos junto al EXE. El verificador los prepara automáticamente. |
| EpicPlus.exe --red | Carga de la página principal. No confirma que una película esté disponible. |

Las pruebas locales no certifican reproducción remota ni aceleración por GPU. Para la comprobación manual, abre un canal, una película y un episodio autorizados. Verifica imagen y audio, pausa, salto, regreso a la ficha y pantalla completa.

## Privacidad y precarga

La función de preferencias está activada por defecto. Cuenta selecciones de Películas y Series por separado. Cuando una sección alcanza tres selecciones y supera a la otra, se considera preferida. Al sumar 16 selecciones se reducen los contadores a la mitad. La función no registra títulos, búsquedas ni direcciones de video.

Los contadores y la configuración se guardan en localStorage por dominio bajo epic.desktop.pref.v1. Los scripts del mismo origen pueden leer esos datos. F6 permite borrarlos y desactivar la función. Los usuarios del mismo perfil comparten preferencias.

Se puede anticipar una sección por documento, una vez disponible la portada. Se evalúa a los 5 y 15 segundos y al entrar en Pelis. Se omite si hay video activo, conexión lenta, ahorro de datos, página oculta o datos ya disponibles. Las consultas generan tráfico hacia el servicio. No se precargan episodios ni películas.

## Solución de problemas

| Síntoma | Comprobación |
|---|---|
| Falta WebView2 | Verifica el Runtime y que la carpeta de la aplicación contenga las tres DLL x64. Al compilar, revisa EPIC_WEBVIEW2_DIR. |
| HostNameNotResolved | Comprueba el sitio en el navegador de Windows. La app reintenta progresivamente hasta un intervalo de 30 segundos. F5 reintenta de inmediato. |
| No aparece un título | Usa dos o más letras en Buscar. Revisa la disponibilidad de la web y su interfaz. |
| Video sin imagen | Pulsa F2 y comprueba que VLC x64 esté instalado. F9 intenta abrir una fuente directa disponible. |
| Barra deshabilitada | La fuente puede ser una emisión en directo o no proporcionar duración ni permiso para saltar. |
| SmartScreen advierte del instalador | Los binarios no tienen firma digital. Comprueba las sumas SHA-256 publicadas en la Release. |
| Instalador o compilador no puede escribir | Cierra Epic y verifica permisos de escritura en la carpeta de destino. |

estado.log registra eventos técnicos. epic-test.txt contiene resultados de pruebas. Evita compartir perfiles, datos de sesión y registros sin revisar.

## Desinstalar

Cierra Epic. La instalación por usuario se ubica en %LOCALAPPDATA%\Programs\EpicPlusTV. Para desinstalar, elimina solo esa carpeta de la aplicación y los accesos EPIC+ TV Desktop de Inicio y Escritorio. El perfil web permanece separado. La versión portable se retira eliminando su propia carpeta una vez cerrada.
