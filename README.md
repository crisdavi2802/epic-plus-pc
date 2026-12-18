# EPIC+ TV (PlayLatam) para PC Linux (simulando iPhone)

> **Solo para Linux.** Proyecto **no oficial** (no afiliado a PlayLatam/EPIC+ TV).
>
> Esta app abre PlayLatam en una ventana WebKitGTK simulando un **celular iPhone** (User-Agent iPhone + modo app instalada/standalone), para que la web funcione en PC.
>
> **Depende del navegador/motor web:** usa WebKitGTK (GTK + WebKit2GTK, el motor tipo navegador). También se instala Epiphany como dependencia en los paquetes.

Lanzador WebKitGTK para abrir `https://playlatam.site/iphone/` en Linux simulando:
- User-Agent iPhone
- modo app instalada / standalone (`navigator.standalone=true` + `display-mode: standalone`)

Esto permite pasar la validación de la web (la pantalla "Guárdala como app").

## Contenido
- `src/` código fuente (script + icono + .desktop)
- `deb/` archivos de empaquetado Debian
- `rpm/` spec RPM
- `arch/PKGBUILD` receta Arch Linux
- `flatpak/` manifiesto Flatpak/Flathub (`site.playlatam.iPhone.yml`)
- `dist/` artefactos compilados/generados
- `build-all.sh` script de compilación

## Instalar DEB (Ubuntu/Debian)
```bash
sudo apt install ./dist/playlatam-iphone_1.0.0_all.deb
```

## Instalar RPM (Fedora)
```bash
sudo dnf install ./dist/playlatam-iphone-1.0.0-1.noarch.rpm
```

## Instalar Arch Linux
```bash
sudo pacman -U ./dist/playlatam-iphone-1.0.0-1-any.pkg.tar.zst
```

## Arch Linux (compilar paquete desde PKGBUILD)
```bash
cd arch
cp ../src/* .
makepkg -f
sudo pacman -U playlatam-iphone-*.pkg.tar.zst
```

## Flatpak (compilar)
Requiere `flatpak-builder` y runtime GNOME:
```bash
cd flatpak
flatpak install flathub org.gnome.Platform//48 org.gnome.Sdk//48
flatpak-builder --user --install-deps-from=flathub --force-clean build-dir site.playlatam.iPhone.yml
flatpak-builder --run build-dir site.playlatam.iPhone.yml playlatam-iphone
```

## Uso
- Menú: **EPIC+ TV (iPhone)**
- Terminal: `playlatam-iphone`
- `Esc` = volver atrás
- Aceleración por hardware (por defecto `always`):
  - `EPICPLUS_HWACCEL=never playlatam-iphone`
  - `EPICPLUS_HWACCEL=ondemand playlatam-iphone`
  - `EPICPLUS_HWACCEL=always playlatam-iphone`

## Windows (no oficial)
Hay una versión Windows basada en WebView2 en `windows/` (mismo enfoque: simula iPhone + modo app instalada).

Compilar en Windows:
```powershell
cd windows/src
dotnet publish -c Release -r win-x64 --self-contained false -p:PublishSingleFile=true -o ../dist
```

También hay workflow de GitHub Actions (`.github/workflows/build-windows.yml`) para generar el `.exe`.
