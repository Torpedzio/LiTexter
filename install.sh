#!/bin/bash
set -e

APP_NAME="litexter"
PROJECT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
DESKTOP_FILE="${PROJECT_DIR}/deploy/linux/${APP_NAME}.desktop"
ICON_SRC="${PROJECT_DIR}/deploy/icons/hicolor"
BUILD_DIR="${PROJECT_DIR}/LiTexter.Desktop/bin/Release/net8.0/linux-x64/publish"

echo "Budowanie aplikacji (self-contained)..."
dotnet publish "${PROJECT_DIR}/LiTexter.Desktop/LiTexter.Desktop.csproj" \
  -c Release \
  -r linux-x64 \
  --self-contained true \
  -p:PublishSingleFile=true \
  -p:IncludeNativeLibrariesForSelfExtract=true \
  -p:DebugType=None \
  -p:DebugSymbols=false

echo "Kompilacja zakończona"

EXECUTABLE="LiTexter.Desktop"
if [ ! -f "${BUILD_DIR}/${EXECUTABLE}" ]; then
  echo "Blad: Nie znaleziono pliku wykonywalnego '${EXECUTABLE}' w ${BUILD_DIR}"
  echo "Dostepne pliki:"
  ls -lh "${BUILD_DIR}/" 2>/dev/null || echo "Katalog nie istnieje"
  exit 1
fi

echo "Znaleziono plik wykonywalny: ${EXECUTABLE}"
mv "${BUILD_DIR}/${EXECUTABLE}" "${BUILD_DIR}/${APP_NAME}"
chmod +x "${BUILD_DIR}/${APP_NAME}"

echo "Instalowanie pliku wykonywalnego do /usr/local/bin..."
sudo install -Dm755 "${BUILD_DIR}/${APP_NAME}" "/usr/local/bin/${APP_NAME}"

echo "Instalowanie ikon systemowych..."
for size in 128x128 256x256 512x512; do
  ICON_PATH="${ICON_SRC}/${size}/apps/${APP_NAME}.png"
  if [ ! -f "${ICON_PATH}" ]; then
    echo "Blad: Brak ikony: ${ICON_PATH}"
    exit 1
  fi
  sudo install -Dm644 "${ICON_PATH}" "/usr/share/icons/hicolor/${size}/apps/${APP_NAME}.png"
done
sudo gtk-update-icon-cache /usr/share/icons/hicolor -f -t 2>/dev/null || true

echo "Instalowanie pliku .desktop..."
if [ ! -f "${DESKTOP_FILE}" ]; then
  echo "Blad: Brak pliku .desktop: ${DESKTOP_FILE}"
  exit 1
fi
sudo install -Dm644 "${DESKTOP_FILE}" "/usr/share/applications/${APP_NAME}.desktop"

echo "Odswiezanie cache aplikacji..."
sudo update-desktop-database -q /usr/share/applications 2>/dev/null || true

echo ""
echo "LiTexter zostal zainstalowany!"
echo "  Menu start: 'LiTexter'"
echo "  Terminal: litexter [plik.txt]"
echo "  Dwuklik na plik .txt w menedzerze plikow"
