# The tests' MSYS (the architect, 2026-11-09; DECISIONS "the tests' MSYS pinned"). MSYS is never a requirement of
# C#Bash, its build or its deploy: a case that needs an MSYS program sources this file, from the tests folder (the
# runner's working directory):  . cases/msys_pin.inc
# Its usr/bin is msys in tools/build.config (2026-12-01; until then a pin written here, else the first PATH folder holding
# msys-2.0.dll): a folder holding msys-2.0.dll; `none`, or a folder without it: the case prints one line, `BYPASSED:
# <reason>`, which the runner reports loudly, never as a failure; not set: the case stops, naming the file and the key.
# The folder goes first on the case's PATH and is MSYS_BIN. On Linux (a reference run of a case) nothing is done.
case $OSTYPE in
	linux*) MSYS_BIN= ;;
	*)
		. ../tools/build-config.sh; build_config msys
		MSYS_BIN=$bc_msys
		[ -n "$MSYS_BIN" ] || { echo "BYPASSED: no MSYS (msys = none in tools/build.config)"; exit 0; }
		[ -f "$MSYS_BIN/msys-2.0.dll" ] || { echo "BYPASSED: no MSYS ($MSYS_BIN, msys in tools/build.config, holds no msys-2.0.dll)"; exit 0; }
		PATH="$MSYS_BIN:$PATH"
		;;
esac
