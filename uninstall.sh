#!/bin/bash

APP_NAME="litexter"

echo "Removing exetuable file..."
sudo rm -f "/usr/local/bin/${APP_NAME}"

echo "Removing icons"
sudo rm -f /usr/share/icons/hicolor/128x128/apps/${APP_NAME}.png
sudo rm -f /usr/share/icons/hicolor/256x256/apps/${APP_NAME}.png
sudo rm -f /usr/share/icons/hicolor/512x512/apps/${APP_NAME}.png
sudo gtk-update-icon-cache /usr/share/icons/hicolor -f -t 2>/dev/null || true

echo "Removing .desktop..."
sudo rm -f "/usr/share/applications/${APP_NAME}.desktop"
sudo update-desktop-database -q /usr/share/applications 2>/dev/null || true

echo -e "Litexter uninstalled"
