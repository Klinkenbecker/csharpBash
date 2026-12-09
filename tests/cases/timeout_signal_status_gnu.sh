# 2026-12-08 (bugs list 40): the status timeout gives when it stops a command itself stands for the signal named, as
# when GNU's timeout signals a program. An in-process command (`sleep` is a builtin here, so is a function): KILL gives
# 137 (with or without --preserve-status; 124 under --foreground, whose KILL does not reach timeout itself), and
# --preserve-status gives 128 + the signal (INT 130, HUP 129, `-s 2` 130); it gave 124 for KILL and 143 with
# --preserve-status whatever the signal. An external one under --foreground (stopped outright: no group to send
# Ctrl+Break to) with --preserve-status: 128 + the signal; it gave 143. Expected: GNU's timeout 8.32 under WSL with
# sleep (bash prints "Killed" on stderr when the KILL takes timeout too: not compared); the -p and -f lines authored from
# POSIX.1-2024 (8.32 refuses them), the function line authored (GNU's timeout cannot run one), the ping lines GNU's with
# sleep (ping, Windows' own, is the external program here).
timeout -s KILL 0.3 sleep 3; echo "1: $?"
timeout --preserve-status -s KILL 0.3 sleep 3; echo "2: $?"
timeout -p -s KILL 0.3 sleep 3; echo "3: $?"
timeout --foreground -s KILL 0.3 sleep 3; echo "4: $?"
timeout --foreground --preserve-status -s KILL 0.3 sleep 3; echo "5: $?"
timeout -f -s KILL 0.3 sleep 3; echo "6: $?"
timeout --preserve-status 0.3 sleep 3; echo "7: $?"
timeout --preserve-status -s INT 0.3 sleep 3; echo "8: $?"
timeout --preserve-status -s HUP 0.3 sleep 3; echo "9: $?"
timeout --preserve-status -s 2 0.3 sleep 3; echo "10: $?"
timeout -s INT 0.3 sleep 3; echo "11: $?"
timeout --preserve-status -k 0.3 0.3 sleep 3; echo "12: $?"
f() { sleep 3; }
timeout -s KILL 0.3 f; echo "13: $?"
timeout --foreground --preserve-status -s INT 0.3 ping -n 4 127.0.0.1 > /dev/null; echo "14: $?"
timeout --foreground --preserve-status -s HUP 0.3 ping -n 4 127.0.0.1 > /dev/null; echo "15: $?"
timeout --foreground -s INT 0.3 ping -n 4 127.0.0.1 > /dev/null; echo "16: $?"
