# 2026-12-24 (bugs list 53): `wait` for a background program ended by `kill` or `pkill` gave 255 (Windows' exit code for it),
# where bash gives 128 + the signal; a ( ) job gave 143 whatever the signal; and `pkill -0`, which only looks, ended the
# program. A program that ended by itself, or a trap's own exit, keeps its status.
# Expected: GNU bash 5.1 via WSL, where the program is /bin/sleep (here PING.EXE).
exec 2>/dev/null   # bash's "Killed" notices
if [ -e /proc/version ] && [ "$OSTYPE" = linux-gnu ]; then
	prog() { P=(/bin/sleep "$1"); pat="/bin/sleep $1"; }; fail=(/bin/sh -c 'exit 7')
else
	prog() { P=(C:/Windows/System32/PING.EXE -n "$1" 127.0.0.1); pat="-n $1 127"; }; fail=(C:/Windows/System32/cmd.exe //c 'exit 7')
fi
for s in TERM KILL HUP 9 SIGUSR1; do
	prog 31; "${P[@]}" > /dev/null & p=$!; sleep 1
	kill -$s $p; wait $p; echo "kill -$s: $?"
done
prog 31; "${P[@]}" > /dev/null & p=$!; sleep 1; kill $p; wait $p; echo "kill: $?"
prog 31; "${P[@]}" > /dev/null & sleep 1; kill -KILL %%; wait %%; echo "kill -KILL %%: $?"
for s in -TERM -9 --signal=KILL; do
	prog 37; "${P[@]}" > /dev/null & p=$!; sleep 1
	pkill $s -f -- "$pat"; echo "pkill $s: $?"; wait $p; echo "  its status: $?"
done
prog 41; "${P[@]}" > /dev/null & p=$!; sleep 1
pkill -0 -f -- "$pat"; echo "pkill -0: $?"; sleep 0.5; kill -0 $p; echo "  still running: $?"
kill $p; wait $p
pkill -0 -f -- "$pat"; echo "pkill -0, none left: $?"
( while :; do sleep 0.1; done ) & p=$!; sleep 0.5; kill -KILL $p; wait $p; echo "a ( ) loop, KILL: $?"
( while :; do sleep 0.1; done ) & p=$!; sleep 0.5; kill $p; wait $p; echo "a ( ) loop, TERM: $?"
"${fail[@]}" & p=$!; wait $p; echo "a program that ends by itself: $?"
"${fail[@]}" & p=$!; sleep 1; kill $p; echo "kill, too late: $?"; wait $p; echo "  its status: $?"
