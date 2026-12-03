# 2026-12-03 (his ruling: timeout follows POSIX.1-2024; bugs list 38): -f is --foreground and stops the command alone,
# its descendants left running ("Only time out the utility itself, not its descendants"); -p is --preserve-status and
# gives the status the signal leaves (137 after KILL, 143 after TERM), not a stopped process's 255. A C#Bash command's
# own children still end with it (each shell's children do). Expected: the statuses GNU's timeout 8.32 gives with
# --foreground / --preserve-status (measured with sleep), the -f and -p lines authored from POSIX.1-2024 (8.32 refuses
# them); the descendant lines authored (Windows: cmd as the command, a C#Bash grandchild that writes a file).
d=$(mktemp -d) && cd "$d" || exit 1
timeout --preserve-status -s KILL 0.5 ping -n 4 127.0.0.1 > /dev/null; echo "1: $?"
timeout -p -s KILL 0.5 ping -n 4 127.0.0.1 > /dev/null; echo "2: $?"
timeout -s KILL 0.5 ping -n 4 127.0.0.1 > /dev/null; echo "3: $?"
timeout --foreground -s KILL 0.5 ping -n 4 127.0.0.1 > /dev/null; echo "4: $?"
timeout -f -s KILL 0.5 ping -n 4 127.0.0.1 > /dev/null; echo "5: $?"
timeout -pf 0.5 ping -n 4 127.0.0.1 > /dev/null; echo "6: $?"
timeout -f 0.5 ping -n 4 127.0.0.1 > /dev/null; echo "7: $?"
timeout -f 5 "$BASH" -c 'exit 3'; echo "8: $?"
timeout -p 5 "$BASH" -c 'exit 3'; echo "9: $?"
printf 'sleep 1; echo survived > g.txt\n' > gc.sh
probe() {   # $1: a label; the rest: timeout's options; the command starts a C#Bash grandchild that writes g.txt after 1 s
	local label=$1; shift
	rm -f g.txt
	timeout "$@" 0.4 cmd //c "$BASH gc.sh"; local rc=$?
	sleep 1.6
	[ -f g.txt ] && echo "$label: $rc, grandchild survived" || echo "$label: $rc, grandchild stopped"
	}
probe 10 -s KILL
probe 11 -f -s KILL
probe 12 --foreground -s KILL
rm -f g.txt
timeout -f -s KILL 0.4 "$BASH" -c "\"\$BASH\" gc.sh; :"; rc=$?
sleep 1.6
[ -f g.txt ] && echo "13: $rc, grandchild survived" || echo "13: $rc, grandchild stopped"
cd / && rm -rf "$d"
