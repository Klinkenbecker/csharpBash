# 2026-12-03 (the architect's ruling, web-3b's request): `ulimit -v` (memory, KiB) and `-t` (CPU seconds) hold the
# programs the shell starts to Windows job limits; a subshell's limits end with it; bash's other limits say they are not
# available (1); a bad value 1, an unknown option 2. Expected: authored; the -a lines as GNU bash 5.1 prints them
# (measured), the CPU stop's status as GNU's (137: `ulimit -t` sets the hard limit too, Linux's KILL). Contained: every
# child under `timeout`, the memory child capped by the limit under test (its control allocates 200 MB once). The last 7 lines (2026-12-03, build 1124): inherited and detached limits.
ulimit -v; ulimit -t; ulimit -a
( ulimit -v 100000; echo "sub: $(ulimit -v)" ); echo "after: $(ulimit -v)"
( ulimit -t 5 -v 1000; ulimit -t -v; ulimit -v unlimited -t unlimited; ulimit -v )
ulimit -v bogus 2>/dev/null; echo "bogus: $?"
ulimit -z 2>/dev/null; echo "z: $?"
ulimit -n 2>/dev/null; echo "n: $?"
big='printf -v x "%0100000000d" 0; echo "allocated ${#x}"'
echo "no limit: $(timeout 60 "$BASH" -c "$big" 2>/dev/null)"
( ulimit -v 65536; echo "-v 65536: $(timeout 60 "$BASH" -c "$big" 2>/dev/null)" )
( ulimit -v 65536; echo "-v 65536 small: $(timeout 60 "$BASH" -c 'echo small ok')" )
( ulimit -t 1; timeout 30 "$BASH" -c 'while :; do :; done'; echo "cpu: $?" )
# 2026-12-03 (his "yes", open item 10): a nested C#Bash reads the limits it was started under from its job: it shows
# them, cannot raise them (bash's hard-limit refusal, 1), may lower them; a detached program keeps them (`&` in a nested
# script, nohup) and still outlives its script. A top-level shell is unlimited.
d=$(mktemp -d) && cd "$d" || exit 1
( ulimit -v 65536; "$BASH" -c 'echo "nested: $(ulimit -v)"; ulimit -v unlimited 2>/dev/null; echo "raise: $?"; ulimit -v 32768; echo "lower: $? $(ulimit -v)"' )
( ulimit -v 65536; timeout 60 "$BASH" -c "\"\$BASH\" -c '$big' > bg.txt 2>/dev/null & wait"; sleep 0.5; echo "nested &: $(cat bg.txt)" )
( ulimit -v 65536; nohup "$BASH" -c "$big" > nh.txt 2>/dev/null & wait; echo "nohup: $(cat nh.txt)" )
( ulimit -v 65536; "$BASH" -c '"$BASH" -c "sleep 1; echo outlived > o.txt" &'; sleep 2; echo "detached: $(cat o.txt)" )
"$BASH" -c 'echo "top: $(ulimit -v)"'
cd / && rm -rf "$d"
