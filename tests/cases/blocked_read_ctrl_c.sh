# 2026-12-25 (found fixing bugs list 54): Ctrl+C, or `timeout`, on a script WAITING for the keyboard: from build 1206 (Ctrl+C no
# longer ends the process by itself) `read` and `cat` in a script waited on, and only closing the window ended them. (/dev/tty
# waits the same way, but a console without a window has none.)
# A real console, windowless; the Ctrl+C is the event a keypress raises (launch --ctrl-c); the scripts write to a file, as the
# console's own output is not seen here. Expected output: authored (bash's behavior; a console is Windows').
fx="$PWD/../tools/launch/bin/launch.exe"
d=$(mktemp -d) && cd "$d" || exit 1
printf '%s\n' "trap 'echo \"INT trap ran\" >> out; exit 3' INT" 'cat; echo "went on" >> out' > cat.sh
printf '%s\n' "trap 'echo \"INT trap ran\" >> out; exit 3' INT" 'read -r x; echo "went on" >> out' > read.sh
printf '%s\n' 'read -r x; echo "went on" >> out' > plain.sh
printf '%s\n' 'timeout 1 cat; echo "cat: $?" >> out;' > timed.sh
run() { : > out; "$fx" --windowless --console-stdin "${@:2}" --timeout 8 --print --cwd "$PWD" --cmdline "\"$BASH\" $1.sh" > /dev/null; echo "$1: rc=$?"; cat out; }
for s in cat read plain; do run $s --ctrl-c 1500; done
run timed
cd / && rm -rf "$d"
