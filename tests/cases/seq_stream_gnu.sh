# 2026-12-01 (bugs list 34, found while fixing timeout): seq writes as it goes, as GNU's: it built every item first, so
# `seq 1 100000000 | head -1` took 1.7 s (GNU: 2 ms), and it stopped at 10,000,001 items (`seq 1 20000000 | wc -l` gave
# 10000001). Also as GNU's: a negative number is an operand (`seq -w -5 5` printed 1 to 5); the precision is FIRST's or
# INCR's, never LAST's (`seq 1.5` printed 1.0); -w pads to FIRST's or LAST's width, the sign counted (`seq -w -10 1 5`
# was not padded). Expected output: GNU coreutils 8.32's (WSL).
for a in "-w -5 5" "-w -10 1 5" "1.5" "1 2.00" "0.50 1" "-w 1 50 100" "-w 5 -2 -3" "-w 1 0.25 2" "-1" "-- -2 0" \
	"-s , 1 3" "--separator : 1 3" "-f %.2f 1 2" "1e2 1e2 3e2"; do
	echo "seq $a: $(seq $a | tr '\n' ' ')"
done
echo "count: $(seq 1 20000000 | wc -l)"
s=$EPOCHREALTIME
first=$(seq 1 100000000 | head -1)
ms=$(( (${EPOCHREALTIME/./} - ${s/./}) / 1000 ))
echo "first: $first $( (( ms < 1000 )) && echo 'at once' || echo "after $ms ms")"
