# 2026-12-03 (bugs list 36, found by C#Bash's session): a pattern's end and a regular expression's $ match only at the
# very end of the string, as GNU; .NET's $ also matched before a final newline, so a value ending in a newline matched
# as if it were not there. Controls: a $ in a set, sed's M flag, grep -P's (?m), lines without the newline.
# Expected = GNU bash 5.1, gawk, GNU sed, grep and expr via WSL.
u=$'abc\n'
[[ $u == a*c ]] && echo '1: match' || echo '1: no match'
case $u in a?c) echo '2: match';; *) echo '2: no match';; esac
s=$'aold\nb'
printf '3: [%q]\n' "${s##*old}"
printf '4: [%q]\n' "${s#*old}"
v=$'ab\n'
printf '5: [%q]\n' "${v%a?}"
printf '6: [%q]\n' "${v%%a*}"
printf '7: [%q]\n' "${v/%a?/Z}"
[[ $'a\n' =~ ^a$ ]] && echo '8: match' || echo '8: no match'
[[ $'a\n' =~ a ]] && echo '9: match' || echo '9: no match'
[[ 'a$' =~ a[$]$ ]] && echo '10: match' || echo '10: no match'
printf 'a\n' | awk '{ s = $0 "\n"; t = s; n = sub(/a$/, "X", t); print "11:", (s ~ /a$/), n, match(s, /a$/), (s ~ /a\n$/) }'
printf '12: [%q]\n' "$(printf 'a\n\n' | sed 'N;s/a$/X/')"
printf '13: [%q]\n' "$(printf 'a\n\n' | sed -E 'N;s/a$/X/')"
printf '14: [%q]\n' "$(printf 'a\nb\n' | sed 'N;s/a$/X/M')"
printf '15: [%q]\n' "$(printf 'xa\nb\n' | sed -n '/a$/p')"
echo "16: $(printf 'a\n\0' | grep -zc 'a$') $(printf 'a\n\0' | grep -zEc 'a$') $(printf 'a\n\0' | grep -zPc 'a$') $(printf 'a\n\0' | grep -zxc 'a') $(printf 'a\n\0' | grep -zc -e 'a$' -e 'zz')"
echo "17: $(printf 'a\nb\0' | grep -zPc '(?m)a$') $(printf 'xa\nb\n' | grep -c 'a$')"
echo "18: $(expr $'a\n' : 'a$') $(expr $'a\n' : 'a') $(expr 'ab' : 'a.$')"
printf '19: [%q] [%q]\n' "$(printf 'a\n\n' | sed -n 'N;/a$/Mp')" "$(printf 'a\n\n' | sed -n 'N;/a$/p')"
