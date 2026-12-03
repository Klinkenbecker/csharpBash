# 2026-12-03 (his go: pattern removal made fast): ${s#*LIT} ${s%%LIT*} ${t##*LIT} ${t%LIT*} over 1,000,000 characters
# end within a second: one search for LIT. Each tried a match per prefix or suffix, quadratic (as GNU's still is):
# build 1108 ran past the 30 s limit here (124). Expected: GNU's answers (checked at 1,000 characters), authored, since
# GNU itself takes minutes at this size.
timeout 30 "$BASH" -c '
printf -v z "%01000000d" 0; s=$z/tail; t=/h$z
r=${s#*/}; echo "1: $r"
r=${s%%/*}; echo "2: ${#r}"
r=${t##*/}; echo "3: ${#r}"
r=${t%/*}; echo "4: ${#r}"' < /dev/null
echo "rc=$?"
