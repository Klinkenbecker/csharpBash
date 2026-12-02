# 2026-12-01 (daq-fd): `timeout` stops a running builtin awk at its deadline, as GNU's timeout stops gawk with SIGTERM:
# nothing printed, status 124. Until then awk took no notice: a loop ran to its end and printed, then 124, and
# `while(1)` under timeout never ended. Each loop kind and the record reader are checked; whole, each run here takes
# 1 to 4 s. Expected output: authored (GNU coreutils timeout with gawk, measured under WSL: 124, no output).
check() { if [ "$2" = "$3" ]; then echo "$1 ok"; else echo "$1 BAD [$2] want [$3]"; fi; }
for p in 'while (n < 3e7) n++' 'for (i = 0; i < 3e7; i++) n++' 'do n++; while (n < 3e7)'; do
	out=$(timeout 0.3 awk "BEGIN { $p; print n }"); check "${p%% *}" "$? [$out]" "124 []"
done
out=$(seq 1 10000000 | timeout 0.3 awk '{ n++ } END { print n }'; echo "${PIPESTATUS[1]}")
check records "$out" "124"
