#!/usr/bin/env bash
# Publishes SainiFix for macOS and wraps it in an unsigned SainiFix.app bundle.
# Run on a Mac from the repository root:  bash scripts/publish-macos.sh [osx-arm64|osx-x64]
# Output: artifacts/<rid>/SainiFix.app
# NOT TESTED beyond what you run yourself. The app is NOT code-signed or notarized, so Gatekeeper will warn.
set -euo pipefail

RID="${1:-osx-arm64}"
OUT="artifacts/$RID"
APP="$OUT/SainiFix.app"
VERSION="$(sed -n 's:.*<Version>\(.*\)</Version>.*:\1:p' src/SainiFix.App/SainiFix.App.csproj | head -1)"
VERSION="${VERSION:-0.1.0}"

dotnet restore SainiFix.sln
dotnet test SainiFix.sln -c Release
rm -rf "$OUT"
dotnet publish src/SainiFix.App/SainiFix.App.csproj -c Release -r "$RID" --self-contained true -o "$OUT/publish"

mkdir -p "$APP/Contents/MacOS" "$APP/Contents/Resources"
cp -R "$OUT/publish/." "$APP/Contents/MacOS/"
chmod +x "$APP/Contents/MacOS/SainiFix"

# App icon: build an .icns from the PNG asset using macOS tools.
ICONSET="$OUT/SainiFix.iconset"
mkdir -p "$ICONSET"
for size in 16 32 64 128 256 512; do
  sips -z "$size" "$size" src/SainiFix.App/Assets/sainifix.png --out "$ICONSET/icon_${size}x${size}.png" >/dev/null
done
iconutil -c icns "$ICONSET" -o "$APP/Contents/Resources/SainiFix.icns"
rm -rf "$ICONSET"

cat > "$APP/Contents/Info.plist" <<PLIST
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE plist PUBLIC "-//Apple//DTD PLIST 1.0//EN" "http://www.apple.com/DTDs/PropertyList-1.0.dtd">
<plist version="1.0">
<dict>
  <key>CFBundleName</key><string>SainiFix</string>
  <key>CFBundleDisplayName</key><string>SainiFix</string>
  <key>CFBundleIdentifier</key><string>com.sainifix.desktop</string>
  <key>CFBundleExecutable</key><string>SainiFix</string>
  <key>CFBundleIconFile</key><string>SainiFix</string>
  <key>CFBundlePackageType</key><string>APPL</string>
  <key>CFBundleShortVersionString</key><string>$VERSION</string>
  <key>CFBundleVersion</key><string>$VERSION</string>
  <key>LSMinimumSystemVersion</key><string>12.0</string>
  <key>NSHighResolutionCapable</key><true/>
</dict>
</plist>
PLIST

echo "Built $APP"
echo "Open it with:  open \"$APP\"   (first launch: right-click > Open, because it is not signed)"
