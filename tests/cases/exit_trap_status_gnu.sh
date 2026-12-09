# 2026-12-08 (bugs list 45, found building lastpipe): an EXIT trap reads in $? the status the shell is leaving with:
# after `exit 5` it is 5, in a script, `bash -c`, a subshell, a `$( )`, a function's exit, set -e's exit; `exit` alone
# leaves with $?. It read the status before `exit` (0 after a success). Expected: GNU bash 5.1 under WSL.
( trap 'echo "1: trap $?"' EXIT; exit 5 ); echo "1: $?"
x=$(trap 'echo "2: trap $?"' EXIT; exit 6); echo "$x, 2: $?"
f() { trap 'echo "3: trap $?"' EXIT; exit 7; }; ( f ); echo "3: $?"
( trap 'echo "4: trap $?"' EXIT; false ); echo "4: $?"
( trap 'echo "5: trap $?"' EXIT; true; exit ); echo "5: $?"
( trap 'echo "6: trap $?"' EXIT; false; exit ); echo "6: $?"
( set -e; trap 'echo "7: trap $?"' EXIT; true; false; echo "not here" ); echo "7: $?"
"$BASH" -c 'trap '"'"'echo "8: trap $?"'"'"' EXIT; exit 8' < /dev/null; echo "8: $?"
d=$(mktemp -d) && printf '%s\n' 'trap '"'"'echo "9: trap $?"'"'"' EXIT' 'true' 'exit 9' > "$d/s.sh" && "$BASH" "$d/s.sh" < /dev/null; echo "9: $?"
rm -rf "$d"
( trap 'echo "10: trap $?"' EXIT; exit 300 ); echo "10: $?"
