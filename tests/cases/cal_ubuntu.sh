# 2026-11-29 (bugs list 9): cal as Ubuntu 22.04's (ncal 12.1.7, cal mode), the reference he settled by installing it (in
# WSL 2026-11-29): a month is 22 columns (20 and two spaces), always six week rows; `cal YEAR` and `-y` the whole year,
# three months across under a centered year; `-3` the months around one; an invalid month or option refused, status 64.
# cat -A shows the trailing spaces. Never the current month: expected output must not depend on the day it runs.
for a in "11 2026" "2 2024" "1 2025" "2025" "-y 2025" "-3 11 2026" "13 2025" "--bogus" "-h 11 2026"; do
	echo "== cal $a"; cal $a 2>&1 | cat -A; echo "rc=${PIPESTATUS[0]}"
done
