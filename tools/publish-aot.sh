#!/usr/bin/env bash
# The ship build: Native AOT. One static executable (~7 MB), no .NET runtime on the target. Builds with the supported
# toolchain, the .NET 10 SDK and the VS C++ build tools (docs/DEVELOPING.md "The supported toolchain").
#
#   bash tools/publish-aot.sh [output-dir]        default: dist
#
# It replaces tools/publish-aot.cmd (DECISIONS 2026-12-11 "RULED: ... our scripts are sh, not cmd", step 3), the same
# steps in the same order. TWO PREREQUISITES, both environmental and both on the BUILD machine only:
#   1. the MSVC C++ toolchain and Windows SDK: the ILCompiler shells out to link.exe, which needs the LIB/INCLUDE/PATH
#      that vcvars64.bat sets. vcvars64.bat is cmd's, so cmd runs it once and its environment is read back here.
#   2. vswhere.exe ON PATH. It lives in the VS Installer directory, which vcvars64.bat does NOT add. The ILCompiler runs
#      vswhere to locate the linker and, when it is missing, splices its own error text into the command line it then
#      tries to run - producing
#        error MSB3073: The command ""'vswhere.exe' is not recognized ...
#        ;...\link.exe" @"...link.rsp"" exited with code 123
#      which reads as a missing linker while naming the real linker. That message cost a day's misdiagnosis on
#      2026-09-12. If AOT fails, check vswhere BEFORE concluding the toolchain is absent.
set -u
root="$(cd "$(dirname "$0")/.." && pwd)"
out="${1:-$root/dist}"
die() { echo "publish-aot: $*" >&2; exit "${2:-2}"; }
[ -n "$out" ] && [ "$out" != "/" ] || die "no output directory"

# The newest install with the C++ tools, any edition (Build Tools alone included), asked of vswhere with the component the
# ILCompiler itself requires (DEVELOPING.md "Prerequisites").
installer="C:/Program Files (x86)/Microsoft Visual Studio/Installer"
vswhere="$installer/vswhere.exe"
[ -f "$vswhere" ] || die "no vswhere.exe: install Build Tools for Visual Studio with the C++ tools - see docs/DEVELOPING.md"
vs=$("$vswhere" -latest -products '*' -requires Microsoft.VisualStudio.Component.VC.Tools.x86.x64 -property installationPath | tr -d '\r')
[ -n "$vs" ] || die "no Visual Studio install has the C++ tools (Microsoft.VisualStudio.Component.VC.Tools.x86.x64) - see docs/DEVELOPING.md"
vcvars_dir="${vs//\\//}/VC/Auxiliary/Build"
[ -f "$vcvars_dir/vcvars64.bat" ] || die "vcvars64.bat not found under \"$vs\"."

# vcvars64.bat run by cmd from its own folder as .\vcvars64.bat (no quoted path: one would reach cmd as \", KNOWN_LIMITATIONS; not a bare
# name: NoDefaultCurrentDirectoryInExePath may stop cmd searching its folder), its
# environment printed by `set` and exported here; names the shell cannot hold (ProgramFiles(x86)) are left as they are
env_dump=$(cd "$vcvars_dir" && MSYS2_ARG_CONV_EXCL='*' cmd.exe /d /c 'call .\vcvars64.bat >nul 2>&1 && set') || die "vcvars64 failed"
while IFS= read -r line; do
	line=${line%$'\r'}
	name=${line%%=*}; value=${line#*=}
	case $name in
		[Pp][Aa][Tt][Hh]) export PATH="$value" ;;
		[A-Za-z_]*) [[ $name =~ ^[A-Za-z_][A-Za-z0-9_]*$ ]] && export "$name=$value" ;;
	esac
done <<< "$env_dump"
[ -n "${LIB-}" ] || die "vcvars64 set no LIB: its environment was not read back"

export PATH="$installer;$PATH"
command -v vswhere.exe > /dev/null || die "vswhere.exe is not on PATH - see the note above"
command -v link.exe > /dev/null || die "link.exe is not on PATH after vcvars"

cd "$root" || die "cannot enter $root"
# obj MUST go: a stale intermediate is silently reused and the new settings are ignored. So must the AOT bin folder: a
# native Bash.pdb left there on 2026-10-18 was copied into every publish since (found 2026-11-05; never shipped: deploy
# takes only Bash.exe).
rm -rf Bash/obj Bash/bin/x64/Release "$out"
# IlcUseEnvironmentalTools: link with the install found above (vcvars64 set LIB and PATH). Without it the ILCompiler runs
# its own vswhere with -prerelease and, here, linked with a prerelease VS 2026 (found 2026-11-15).
dotnet publish Bash/Bash.csproj -c Release -r win-x64 -p:PublishAot=true -p:IlcUseEnvironmentalTools=true -p:DebugType=none -o "$out" --nologo -v q < /dev/null \
	|| die "FAILED" 1
# No debug symbols in any release build (the global standing order, 2026-11-05): the output must hold no .pdb.
compgen -G "$out/*.pdb" > /dev/null && die "a .pdb is in $out - no debug symbols may ship" 1

echo
"$out/Bash.exe" --version < /dev/null
echo "size: $(wc -c < "$out/Bash.exe") bytes"
