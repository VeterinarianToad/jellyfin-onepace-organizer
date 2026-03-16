#!/usr/bin/env bash
# ─────────────────────────────────────────────────────────────────────────────
# build.sh — Build One Pace plugin for Jellyfin 10.11.6
#
# Usage:
#   chmod +x build.sh
#   ./build.sh
#
# The compiled DLL will be placed in:
#   dist/JWueller.Jellyfin.OnePace.dll
#
# To install, copy that DLL to your Jellyfin plugins directory (see below).
# ─────────────────────────────────────────────────────────────────────────────

set -euo pipefail

PLUGIN_NAME="JWueller.Jellyfin.OnePace"
PROJECT_DIR="JWueller.Jellyfin.OnePace"
DIST_DIR="dist"

echo "==> Cleaning previous build..."
rm -rf "$DIST_DIR"
mkdir -p "$DIST_DIR"

echo "==> Restoring NuGet packages..."
dotnet restore "$PROJECT_DIR/$PLUGIN_NAME.csproj"

echo "==> Building in Release mode..."
dotnet publish "$PROJECT_DIR/$PLUGIN_NAME.csproj" \
    --configuration Release \
    --output "$DIST_DIR" \
    --no-restore

echo ""
echo "✓ Build complete!"
echo ""
echo "  Output: $DIST_DIR/$PLUGIN_NAME.dll"
echo ""
echo "─── Installation ──────────────────────────────────────────────────────"
echo ""
echo "  1. Stop Jellyfin."
echo ""
echo "  2. Create the plugin directory if it does not exist:"
echo "       Linux (native):   ~/.local/share/jellyfin/plugins/OnePace_3.0.0.0/"
echo "       Linux (Docker):   /config/plugins/OnePace_3.0.0.0/"
echo "       Windows:          %APPDATA%\\Jellyfin\\plugins\\OnePace_3.0.0.0\\"
echo "       macOS:            ~/.local/share/jellyfin/plugins/OnePace_3.0.0.0/"
echo ""
echo "  3. Copy the DLL:"
echo "       cp $DIST_DIR/$PLUGIN_NAME.dll <plugin_dir>/"
echo ""
echo "  4. Start Jellyfin."
echo ""
echo "  5. In Dashboard → Plugins you should now see 'One Pace'."
echo "───────────────────────────────────────────────────────────────────────"
