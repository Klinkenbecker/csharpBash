# 2026-12-19 (bugs list 50): `read -t` on a pipe gives up at the timeout with 142 (bash's
# 128 + SIGALRM), keeps the partial input it read, and loses nothing a later read wants; `-t 0` only asks whether input
# is waiting and reads none. It was accepted and ignored: read waited for the writer to end. Expected output: GNU
# bash 5's (stdout only: the bad-timeout message goes to stderr).
sleep 2 | { read -t 0.5 x; echo "1 no data: rc=$? [$x]"; }
{ printf ab; sleep 2; } | { read -t 0.5 x; echo "2 partial: rc=$? [$x]"; }
{ sleep 1; echo late; } | { read -t 0.3 x; echo "3 timed out: rc=$?"; read y; echo "3 next read: [$y]"; }
printf 'x\n' | { read -t 1 k; echo "4 data: rc=$? [$k]"; }
{ sleep 1; } | { read -t 0; echo "5 -t 0, nothing yet: rc=$?"; }
printf 'y\n' | { sleep 0.3; read -t 0; echo "6 -t 0, data waiting: rc=$?"; read z; echo "6 then: [$z]"; }
sleep 2 | { read -t 0.3 -n 1 c; echo "7 -n 1: rc=$? [$c]"; }
read -t abc v < /dev/null; echo "8 bad timeout: rc=$?"
read -t 1 w < /dev/null; echo "9 eof: rc=$? [$w]"
# through a Windows pipe: from a child shell, and a child shell's own stdin (a script's, as a bench loop reads it)
"$BASH" -c 'sleep 2' | { read -t 0.5 x; echo "10 from a child: rc=$? [$x]"; }
"$BASH" -c 'echo q' | { sleep 0.3; read -t 0; echo "11 -t 0 from a child, data waiting: rc=$?"; read z; echo "11 then: [$z]"; }
sleep 2 | "$BASH" -c 'read -t 0.5 x; echo "12 a child shell'"'"'s stdin: rc=$? [$x]"'
printf 'w\n' | "$BASH" -c 'sleep 0.3; read -t 0; echo "13 -t 0 on its stdin, data waiting: rc=$?"; read v; echo "13 then: [$v]"'
sleep 2 | "$BASH" -c 'read -t 0; echo "14 -t 0 on its stdin, nothing yet: rc=$?"'
