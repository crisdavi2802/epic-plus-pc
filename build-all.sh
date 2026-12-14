#!/usr/bin/env bash
set -euo pipefail
ROOT="$(cd "$(dirname "$0")" && pwd)"
DIST="$ROOT/dist"
mkdir -p "$DIST"

echo "[1/4] DEB"
TMP=$(mktemp -d)
mkdir -p "$TMP/pkg/DEBIAN" "$TMP/pkg/usr/local/bin" "$TMP/pkg/usr/share/applications" "$TMP/pkg/usr/share/icons/hicolor/180x180/apps"
cp "$ROOT/src/playlatam-iphone" "$TMP/pkg/usr/local/bin/playlatam-iphone"
cp "$ROOT/src/playlatam-iphone.desktop" "$TMP/pkg/usr/share/applications/playlatam-iphone.desktop"
cp "$ROOT/src/playlatam-iphone.png" "$TMP/pkg/usr/share/icons/hicolor/180x180/apps/playlatam-iphone.png"
cp "$ROOT/deb/DEBIAN/control" "$TMP/pkg/DEBIAN/control"
cp "$ROOT/deb/DEBIAN/postinst" "$TMP/pkg/DEBIAN/postinst"
chmod 755 "$TMP/pkg/usr/local/bin/playlatam-iphone" "$TMP/pkg/DEBIAN/postinst"
dpkg-deb --build --root-owner-group "$TMP/pkg" "$DIST/playlatam-iphone_1.0.0_all.deb"
rm -rf "$TMP"

echo "[2/4] RPM"
RPMBUILD=$(mktemp -d)
mkdir -p "$RPMBUILD"/{BUILD,RPMS,SOURCES,SPECS,SRPMS}
cp "$ROOT/src/playlatam-iphone" "$ROOT/src/playlatam-iphone.desktop" "$ROOT/src/playlatam-iphone.png" "$RPMBUILD/SOURCES/"
cp "$ROOT/rpm/SPECS/playlatam-iphone.spec" "$RPMBUILD/SPECS/"
rpmbuild --define "_topdir $RPMBUILD" -bb "$RPMBUILD/SPECS/playlatam-iphone.spec"
cp "$RPMBUILD"/RPMS/noarch/*.rpm "$DIST/"
rm -rf "$RPMBUILD"

echo "[3/4] Arch (requiere makepkg en Arch Linux)"
echo "  -> usar: cd $ROOT/arch && cp ../src/* . && makepkg -f"
echo "  -> o instalar desde fuentes con el PKGBUILD en $ROOT/arch"

echo "[4/4] Flatpak (requiere flatpak-builder + org.gnome.Platform//48)"
echo "  -> usar: cd $ROOT/flatpak && flatpak-builder --user --install-deps-from=flathub --force-clean build-dir site.playlatam.iPhone.yml"
echo "  -> bundle: flatpak build-bundle repo $DIST/playlatam-iphone.flatpak site.playlatam.iPhone"

echo "Listo. Artefactos en: $DIST"
ls -lh "$DIST"
