Name:           playlatam-iphone
Version:        1.0.0
Release:        1%{?dist}
Summary:        EPIC+ TV (PlayLatam) en PC modo iPhone/standalone
License:        MIT
URL:            https://playlatam.site/iphone/
BuildArch:      noarch
Source0:        playlatam-iphone
Source1:        playlatam-iphone.desktop
Source2:        playlatam-iphone.png

Requires:       python3
Requires:       python3-gobject
Requires:       gtk3
Requires:       webkit2gtk4.1
Requires:       epiphany
Recommends:     gstreamer1-plugin-libav
Recommends:     gstreamer1-plugins-good
Recommends:     gstreamer1-plugins-bad-free

%description
Lanzador WebKitGTK para abrir https://playlatam.site/iphone/ en Linux.
Simula User-Agent iPhone y modo app instalada (standalone) para pasar la
validacion de la web. Incluye acceso directo con icono.

%install
mkdir -p %{buildroot}%{_bindir}
mkdir -p %{buildroot}%{_datadir}/applications
mkdir -p %{buildroot}%{_datadir}/icons/hicolor/180x180/apps
install -m 0755 %{SOURCE0} %{buildroot}%{_bindir}/playlatam-iphone
install -m 0644 %{SOURCE1} %{buildroot}%{_datadir}/applications/playlatam-iphone.desktop
install -m 0644 %{SOURCE2} %{buildroot}%{_datadir}/icons/hicolor/180x180/apps/playlatam-iphone.png

%files
%{_bindir}/playlatam-iphone
%{_datadir}/applications/playlatam-iphone.desktop
%{_datadir}/icons/hicolor/180x180/apps/playlatam-iphone.png

%changelog
* Mon Dec 14 2026 CactusTV <cactustv@local> - 1.0.0-1
- Version inicial
