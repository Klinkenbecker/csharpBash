# 2026-12-19 (bugs list 51): Ctrl+C in a console reaches a SCRIPT as an interrupt, as in bash: `trap ... INT` runs, a plain
# script ends with 130, and a loop running a program inside $( ) stops with 130 at its next check. Only the interactive
# shell handled Ctrl+C; in a script Windows ended the process wherever it landed, so the trap never ran and a loop starting
# a program every few milliseconds could go on (about 1 run in 12, measured with a real Ctrl+C). The Ctrl+C here is the
# event a keypress raises (launch --ctrl-c). Expected output: authored (bash's behavior; a console is Windows').
fx="$PWD/../tools/launch/bin/launch.exe"
d=$(mktemp -d) && cd "$d" || exit 1
printf '%s\n' "trap 'echo \"INT trap ran\"; exit 3' INT" 'while :; do sleep 1; done' > trap.sh
printf '%s\n' 'sleep 5; echo "not reached"' > plain.sh
printf '%s\n' 'while :; do x=$(C:/Windows/System32/HOSTNAME.EXE); done' > loop.sh
run() { "$fx" --windowless --ctrl-c "$2" --timeout 15 --print --cwd "$PWD" --cmdline "\"$BASH\" $1"; }
run trap.sh 1500; echo "trap.sh: rc=$?"
run plain.sh 1500; echo "plain.sh: rc=$?"
n=0; for ms in 1100 1300 1500 1700 1900; do run loop.sh $ms > /dev/null; [ $? -eq 130 ] && n=$((n+1)); done
echo "loop.sh: $n of 5 stopped with 130"
cd / && rm -rf "$d"
