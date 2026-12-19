# 2026-12-19 (KNOWN_ISSUES "`read -t` does not time out on a console"): `read` from a console with -t or -n reads key by
# key, as bash reads a terminal for them: -t gives up at the timeout with 142 and keeps what was typed, -n takes its keys
# without Enter. The shell runs in a console of its own with that console as its stdin (launch --console-stdin), and the
# keys are typed into it (launch --keys). Expected output: authored (bash on a terminal; a console is Windows').
fx="$PWD/../tools/launch/bin/launch.exe"
d=$(mktemp -d) && cd "$d" || exit 1
cat > r.sh <<'EOS'
exec > "$1" 2>/dev/null
s=$EPOCHREALTIME
case $2 in
	key) read -r -t 3 -s -n 1 v ;;
	none) read -r -t 1 -s -n 1 v ;;
	line) read -r -t 3 -s v ;;
	partial) read -r -t 1 -s v ;;
	raw) read -r -s -n 1 v ;;
esac
rc=$? t=$(( (${EPOCHREALTIME/./} - ${s/./}) / 1000 ))
w=quick; [ $t -ge 900 ] && w="about 1 s"; [ $t -ge 2500 ] && w=slow
echo "$2: rc=$rc [$v] $w"
EOS
run() { local k=(); [ -n "${3-}" ] && k=(--keys 300 "$3"); "$fx" --windowless --console-stdin "${k[@]}" --timeout 10 --out "$PWD/o.txt" --cmdline "\"$BASH\" r.sh \"$PWD/o.txt\" $1" > /dev/null; cat o.txt; }
run none
run key "" x
run line "" "ab
"
run partial "" ab
run raw "" q
cd / && rm -rf "$d"
