# 2026-12-25 (bugs list 54, msp430-e0): `timeout` did not stop a builtin that was waiting for input: `sleep 60 | timeout 2 cat`
# took 60 s, every text command alike, since the interrupt was only looked at between reads. The wait itself is ended now
# (BlockedIo): in an in-process pipe, in this shell's own stdin (a Windows pipe), and in a write to a full pipe; a job
# killed while it waits says 143. What came before the timeout is kept, and what comes after is there for the next reader.
# Expected: GNU bash 5.1 via WSL (times as "in time": under 2.5 s where the input ends after 4).
took() { local t=$(( (${EPOCHREALTIME/./} - ${1/./}) / 1000 )); [ $t -lt 2500 ] && echo "in time" || echo "$t ms"; }
d=$(mktemp -d); n=0
for c in "cat" "cat -n" "cat -" "head -3" "tail -1" "wc -l" "wc -c" "grep x" "sort" "sed s/a/b/" "awk 1" "tr a b" "cut -c1" \
         "uniq" "nl" "tee /dev/null" "md5sum" "od -c" "xargs echo"; do
	n=$((n + 1)); sleep 4 | { s=$EPOCHREALTIME; timeout 1 $c > /dev/null; echo "$c: $? $(took $s)" > $d/$n; } &
done
wait; cat $d/* | sort; rm -r $d
echo "== the shell's own stdin"
sleep 4 | "$BASH" -c 's=${EPOCHREALTIME/./}; timeout 1 cat; r=$?; [ $((${EPOCHREALTIME/./} - s)) -lt 2500000 ] && echo "cat: $r in time"; echo "goes on"'
echo "== a child shell waiting"
sleep 4 | { s=$EPOCHREALTIME; timeout 1 "$BASH" -c cat; echo "$? $(took $s)"; }
echo "== a full pipe"
{ { s=$EPOCHREALTIME; timeout 1 yes; echo "yes: $? $(took $s)" >&2; } | sleep 4; } 2>&1
echo "== a job killed while it waits"
sleep 4 | { ( cat ) & p=$!; sleep 0.5; kill $p; wait $p; echo $?; }
echo "== nothing lost"
{ echo one; sleep 3; echo two; } | { timeout 1 cat; echo "$?"; cat; }
echo "== again and again"
for i in 1 2 3 4 5 6 7 8 9 10; do sleep 0.4 | timeout 0.05 cat; echo -n "${PIPESTATUS[1]} "; done; echo
