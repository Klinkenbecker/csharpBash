# 2026-12-08 (his go): `shopt -s lastpipe` runs a pipeline's last stage in the shell itself (job control is off in a
# script): what it sets stays (read, a loop's variables, cd), and exit, return, break and continue act on the shell, which
# does not wait for the earlier stages then. Off, or inside `$( )`, `( )` or a stage of another pipeline, each stage is
# a subshell as before. Expected: GNU bash 5.1 under WSL (the timings bounded, not printed).
shopt -s lastpipe
echo a | read v; echo "1: v=$v"
echo b | while read l; do n=$l; done; echo "2: n=$n"
d=$PWD; t=$(mktemp -d); mkdir "$t/sub"; cd "$t"; echo sub | { read x; cd "$x"; }; case $PWD in */sub) echo "3: cd stayed";; *) echo "3: cd lost";; esac; cd "$d"; rm -rf "$t"
false | true; echo "4: ${PIPESTATUS[*]}"
! echo c | read w; echo "5: $? w=$w"
f() { echo z | return 4; echo "f went on"; }; f; echo "6: f=$?"
for i in 1 2 3; do echo q | break; done; echo "7: i=$i"
for i in 1 2 3; do echo q | continue; echo "not here $i"; done; echo "8: i=$i"
r=$(echo d | read u; echo "u=$u"); echo "9: $r"
( echo e | read s; echo "10: s=$s" )
echo h | { read k; k2=$k; } | cat; echo "11: k2=$k2"
x=0; printf '1\n2\n3\n' | while read m; do x=$((x + m)); done; echo "12: x=$x"
echo y | { read p; [ "$p" = y ] && echo "13: read in a group"; }; echo "13: p=$p"
shopt -u lastpipe; echo j | read o; echo "14 (off): o=$o"; shopt -s lastpipe
"$BASH" -c 'shopt -s lastpipe; echo k | exit 3; echo "not here"' < /dev/null; echo "15: exit $?"
"$BASH" -c 'set -e; shopt -s lastpipe; echo a | { false; echo "not here"; }; echo "not here"' < /dev/null; echo "16: set -e $?"
"$BASH" -c 'shopt -s lastpipe; trap "echo 17: exit trap \$?" EXIT; echo k | exit 5' < /dev/null; echo "17: $?"
s=$SECONDS; "$BASH" -c 'shopt -s lastpipe; sleep 3 | exit 2' < /dev/null; rc=$?; [ $((SECONDS - s)) -lt 2 ] && echo "18: exit at once, $rc" || echo "18: waited, $rc"
"$BASH" -c 'shopt -s lastpipe; trap "echo err \$?" ERR; true | false; echo | { false; true; }; echo end' < /dev/null; echo "19: $?"
