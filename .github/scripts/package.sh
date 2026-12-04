#!/usr/bin/env bash
# Publishes ByteMemory for one runtime and builds its installer and update packages with Velopack.
#   usage: package.sh <rid> <version> <out-dir>
#   rids:  win-x64 | linux-x64 | osx-x64 | osx-arm64
#
# Output per platform (in <out-dir>), named after the runtime so all platforms share one release:
#   Windows  ByteMemory-win-x64-Setup.exe          installer (per-user, Start menu + desktop shortcut)
#            ByteMemory-win-x64-Portable.zip       no-install copy that still updates itself
#   macOS    ByteMemory-osx-*-Setup.pkg            installer
#            ByteMemory-osx-*-Portable.zip         ByteMemory.app in a zip
#   Linux    ByteMemory-linux-x64.AppImage         single-file app (needs squashfs-tools to build)
#            ByteMemory-<version>-linux-x64.tar.gz plain build for the [devstarbyte] pacman repo
#   all      ByteMemory-<version>-<rid>-full.nupkg, releases.<rid>.json, assets.<rid>.json
#            (what the in-game updater downloads)
#
# Windows and Linux packages can be built on Linux; macOS packages must be built on macOS.
set -euo pipefail

rid="$1"
version="$2"
out="$(mkdir -p "$3" && cd "$3" && pwd)"
root="$(cd "$(dirname "$0")/../.." && pwd)"
work="$(mktemp -d)"
trap 'rm -rf "$work"' EXIT

# Self-contained: players don't need .NET installed.
dotnet publish "$root/ByteMemory.csproj" -c Release -r "$rid" --self-contained true \
  -p:Version="$version" -p:DebugType=none -o "$work/app"
cp "$root/README.md" "$root/LICENSE.md" "$root/THIRD_PARTY_NOTICES.md" "$work/app/"

# Linux also gets a plain tarball (the app plus its desktop entry and icons). The [devstarbyte] pacman
# repo packages it (packaging/arch-repo/), since Arch's own .NET SDK can't build .NET 11 yet.
if [[ "$rid" == linux-* ]]; then
  name="ByteMemory-$version-$rid"
  mkdir -p "$work/tar/$name"
  cp -R "$work/app/." "$work/tar/$name/"
  mkdir -p "$work/tar/$name/linux"
  cp -R "$root/packaging/linux/." "$work/tar/$name/linux/"
  tar -C "$work/tar" -czf "$out/$name.tar.gz" "$name"
fi

common=(
  --packId ByteMemory
  --packVersion "$version"
  --packDir "$work/app"
  --packTitle ByteMemory
  --packAuthors DevStarByte
  --outputDir "$out"
  --runtime "$rid"
  --delta None
)

case "$rid" in
  win-*)
    vpk "[win]" pack "${common[@]}" --channel "$rid" \
      --mainExe ByteMemory.exe --icon "$root/Assets/Icons/bytememory.ico"
    ;;
  linux-*)
    vpk pack "${common[@]}" --channel "$rid" \
      --mainExe ByteMemory --icon "$root/Assets/Icons/bytememory.png" --categories Game
    ;;
  osx-*)
    vpk pack "${common[@]}" --channel "$rid" \
      --mainExe ByteMemory --icon "$root/Assets/Icons/bytememory.icns" --bundleId com.devstarbyte.bytememory
    ;;
  *)
    echo "unknown runtime: $rid" >&2
    exit 1
    ;;
esac

echo "packed $rid $version"
