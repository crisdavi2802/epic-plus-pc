# EPIC+ TV (PlayLatam) para PC — Linux y Windows x64 (simulando iPhone)

> Proyecto **no oficial** (no afiliado a PlayLatam/EPIC+ TV). Usa contenido al que tengas acceso autorizado.
>
> La app abre PlayLatam en una ventana de escritorio simulando un **celular iPhone** (User-Agent iPhone + modo app instalada/standalone), para que la web funcione en PC.

| Plataforma | Motor | Código y documentación | Paquetes |
|---|---|---|---|
| **Windows 11 x64** | WebView2 + libVLC (reproductor integrado) | [`windows/`](windows/) · [README](windows/README.md) · [Guía técnica](windows/GUIA.md) | `EpicPlus-1.0-Windows-x64-Setup.exe` · `EpicPlus-1.0-Windows-x64-Portable.zip` |
| **Linux** (Ubuntu/Debian, Fedora, Arch, Flatpak) | WebKitGTK | raíz del repositorio (`src/`, `deb/`, `rpm/`, `arch/`, `flatpak/`, `dist/`) | `.deb` · `.rpm` · `.pkg.tar.zst` · `.tar.gz` |

## Descargas

Todos los paquetes están en **[Releases](https://github.com/crisdavi2802/epic-plus-pc/releases)**:

- **Windows x64:** instalador y ZIP portable (con las bibliotecas de WebView2 incluidas) → [última release](https://github.com/crisdavi2802/epic-plus-pc/releases/latest).
- **Linux:** paquetes DEB, RPM, Arch y tarball → [release v1.0.0](https://github.com/crisdavi2802/epic-plus-pc/releases/tag/v1.0.0).

---

## Windows 11 x64

Lanzador de escritorio en C# (WinForms + WebView2) con reproductor libVLC integrado para videos directos compatibles. No requiere emulador de Android.

### Requisitos

- Windows 11 x64.
- [Microsoft Edge WebView2 Runtime](https://developer.microsoft.com/microsoft-edge/webview2/) — incluido en Windows 11; en Windows 10 se instala aparte ([instalador directo](https://go.microsoft.com/fwlink/p/?LinkId=2124703)).
- [VLC de 64 bits](https://www.videolan.org/vlc/download-windows.html) (opción **Windows 64-bit**) para el reproductor integrado; se busca en `Program Files\VideoLAN\VLC`.
- Para **compilar**: .NET Framework 4.8 (`csc.exe` x64), PowerShell, `tar.exe` y las bibliotecas WebView2 x64 (el flujo de GitHub Actions las descarga del paquete NuGet oficial).

Las bibliotecas WebView2 (`Microsoft.Web.WebView2.Core.dll`, `Microsoft.Web.WebView2.WinForms.dll` y `WebView2Loader.dll`) ya van incluidas en el instalador y en el ZIP portable.

### Instalar

1. Descarga `EpicPlus-1.0-Windows-x64-Setup.exe` desde [Releases](https://github.com/crisdavi2802/epic-plus-pc/releases/latest).
2. Pulsa **Instalar** y después **Finalizar**. La instalación es por usuario en `%LOCALAPPDATA%\Programs\EpicPlusTV` (no pide administrador) y crea accesos **EPIC+ TV Desktop** en Inicio y Escritorio.
3. Abre **EPIC+ TV Desktop**.

Para actualizar, cierra la aplicación antes de ejecutar el instalador. Los binarios no tienen firma digital, por lo que SmartScreen puede mostrar un aviso.

### Usar sin instalar (portable)

Extrae `EpicPlus-1.0-Windows-x64-Portable.zip` y abre **EpicPlus.exe** manteniendo juntos todos los archivos del ZIP. Si tienes el repositorio clonado, también puedes abrir `windows\playlatam-iphone.cmd`.

### Controles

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

### Compilar desde el código

Desde la carpeta `windows\` del repositorio, en PowerShell:

```powershell
.\build-all.cmd --auto
```

El script compila con `csc.exe` de .NET Framework, copia las bibliotecas WebView2 a `dist\portable` y genera `dist\EpicPlus-1.0-Windows-x64-Setup.exe` y `dist\EpicPlus-1.0-Windows-x64-Portable.zip`. Por defecto busca las bibliotecas WebView2 en la carpeta de Power Query de Office 16; si no la tienes, define `EPIC_WEBVIEW2_DIR` apuntando a una carpeta con las tres DLL (la [guía técnica](windows/GUIA.md#configurar-webview2) incluye un bloque de PowerShell que las descarga del paquete NuGet `Microsoft.Web.WebView2` 1.0.2365.46).

Para ejecutar las pruebas locales:

```powershell
.\windows\tests\verify.ps1
```

### Publicar una release de Windows

El flujo [`.github/workflows/build-windows.yml`](.github/workflows/build-windows.yml) se ejecuta al empujar un tag `v*` (o a mano desde **Actions → Build Windows**): descarga las bibliotecas WebView2 de NuGet, compila, pasa las pruebas locales con VLC y adjunta el instalador, el ZIP portable y `SHA256SUMS.txt` a la Release del tag.

```bash
git tag v1.0.0-windows
git push origin v1.0.0-windows
```

### Estructura de la versión Windows

- `windows/src/` — código C# (`PlayLatam.cs`, `Cine.cs`, `Version.cs`) y scripts inyectados (`atras.js`, `preferencia.js`).
- `windows/installer/` — instalador propio (`SetupEpic.cs`) y receta de empaquetado (`package.cmd`).
- `windows/assets/` — iconos, logo y generador del ICO.
- `windows/dist/` — aplicación portable, instalador y ZIP generados.
- `windows/tests/` — verificador (`verify.ps1`), videos sintéticos MP4/HLS y pruebas de preferencias.
- `windows/GUIA.md` — guía técnica completa (arquitectura, compilación, pruebas, privacidad, desinstalación).

---

## Linux (simulando iPhone)

> **Versión Linux.** Usa WebKitGTK (GTK + WebKit2GTK, el motor tipo navegador). También se instala Epiphany como dependencia en los paquetes.

Lanzador WebKitGTK para abrir `https://playlatam.site/iphone/` en Linux simulando:
- User-Agent iPhone
- modo app instalada / standalone (`navigator.standalone=true` + `display-mode: standalone`)

Esto permite pasar la validación de la web (la pantalla "Guárdala como app").

### Contenido
- `src/` código fuente (script + icono + .desktop)
- `deb/` archivos de empaquetado Debian
- `rpm/` spec RPM
- `arch/PKGBUILD` receta Arch Linux
- `flatpak/` manifiesto Flatpak/Flathub (`site.playlatam.iPhone.yml`)
- `dist/` artefactos compilados/generados
- `build-all.sh` script de compilación

### Instalar DEB (Ubuntu/Debian)
```
sudo apt install ./dist/playlatam-iphone_1.0.0_all.deb
```

### Instalar RPM (Fedora)
```
sudo dnf install ./dist/playlatam-iphone-1.0.0-1.noarch.rpm
```

### Instalar Arch Linux
```
sudo pacman -U ./dist/playlatam-iphone-1.0.0-1-any.pkg.tar.zst
```

### Arch Linux (compilar paquete desde PKGBUILD)
```
cd arch
cp ../src/* .
makepkg -f
sudo pacman -U playlatam-iphone-*.pkg.tar.zst
```

### Flatpak (compilar)
Requiere `flatpak-builder` y runtime GNOME:
```
cd flatpak
flatpak install flathub org.gnome.Platform//48 org.gnome.Sdk//48
flatpak-builder --user --install-deps-from=flathub --force-clean build-dir site.playlatam.iPhone.yml
flatpak-builder --run build-dir site.playlatam.iPhone.yml playlatam-iphone
```

### Uso
- Menú: **EPIC+ TV (iPhone)**
- Terminal: `playlatam-iphone`
- `Esc` = volver atrás
- Aceleración por hardware (por defecto `always`):
  - `EPICPLUS_HWACCEL=never playlatam-iphone`
  - `EPICPLUS_HWACCEL=ondemand playlatam-iphone`
  - `EPICPLUS_HWACCEL=always playlatam-iphone`
