# 2026-12-01 (found with daq-fd's report): `timeout` stops a builtin that reads an in-process pipe, or loops in sed or
# jq, quietly, as GNU's timeout stops a program with SIGTERM: no message, the producer gets a broken pipe (141), timeout
# gives 124 (--preserve-status: 143). Until then every reading tool ran on (`yes | timeout 1 wc -l` never ended), as did
# a sed branch loop and jq's range, and several printed "<tool>: -: Interrupted" once stopped. Expected output: authored
# from GNU coreutils under WSL (`yes | timeout 1 wc -l`: "141 124", no message; --preserve-status: "141 143"). The
# producer is `yes`, endless as in GNU's run: without the fix a reader never ends and the runner stops the case.
for t in 'wc -l' 'cat' 'md5sum' 'sort' 'grep 1' 'cut -c1' 'uniq' 'od -c' 'tail -n 1'; do
	out=$(yes | timeout 0.3 $t 2>&1 > /dev/null; echo "${PIPESTATUS[*]}")
	echo "$t: $out"
done
out=$(yes | timeout --preserve-status 0.3 wc -l 2>&1 > /dev/null; echo "${PIPESTATUS[*]}")
echo "preserve: $out"
out=$(timeout 0.3 sed -n ':a;ba' <<< x 2>&1; echo $?)
echo "sed loop: $out"
out=$(timeout 0.3 jq -n 'reduce range(1e9) as $x (0; . + 1)' 2>&1; echo $?)
echo "jq range: $out"
