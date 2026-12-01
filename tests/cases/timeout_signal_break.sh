# 2026-11-29 (bugs list 29, nonin-0f): timeout sends the signal it names. Any signal but KILL is Ctrl+Break to the
# command's own process group (the console event Windows delivers to a group alone): a program that handles it can
# finish cleanly; -k's KILL follows that long after; KILL stops the tree at once, status 137 as GNU's. It stopped the
# tree for every signal, status 124 always. Windows' ping shows its statistics on Ctrl+Break and carries on, so the
# number of statistics blocks says what reached it: 2 (Ctrl+Break, then its end), 0 (killed), 1 (Ctrl+Break, then
# killed by -k). Expected: authored (Windows-specific; GNU's statuses 124 and 137; English Windows' ping text).
printf 'TERM statistics='; timeout 1 ping -n 3 127.0.0.1 | grep -c statistics; echo "rc=${PIPESTATUS[0]}"
printf 'INT statistics='; timeout -s INT 1 ping -n 3 127.0.0.1 | grep -c statistics; echo "rc=${PIPESTATUS[0]}"
printf 'KILL statistics='; timeout -s KILL 1 ping -n 3 127.0.0.1 | grep -c statistics; echo "rc=${PIPESTATUS[0]}"
printf -- '-k 1 statistics='; timeout -k 1 1 ping -n 6 127.0.0.1 | grep -c statistics; echo "rc=${PIPESTATUS[0]}"
printf -- '-v: '; timeout -v -s INT -k 1 1 ping -n 6 127.0.0.1 2>&1 >/dev/null | tr '\n' '|'; echo
