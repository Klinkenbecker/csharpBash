# 2026-12-03 (his go: pattern removal made fast): ${s#*LIT} ${s##*LIT} ${s%LIT*} ${s%%LIT*} are one search for LIT,
# its first or last occurrence; every other pattern matches spans. Their results on the edges, as GNU's: no
# occurrence, at an end, overlaps, quoted and escaped pattern characters in LIT, an escaped last *, backslashes,
# newlines, non-ASCII, an empty value, a bare *, arrays. Expected = GNU bash 5.1 via WSL.
f=a/b/c.d/e.f
echo "1: ${f#*/} ${f##*/} ${f%/*} ${f%%/*} ${f%.*} ${f%%.*} ${f#*.} ${f##*.}"
echo "2: [${f#*z}] [${f##*z}] [${f%z*}] [${f%%z*}]"
g=/x/
echo "3: [${g#*/}] [${g##*/}] [${g%/*}] [${g%%/*}]"
s=aaa
echo "4: [${s#*aa}] [${s##*aa}] [${s%aa*}] [${s%%aa*}] [${s#*aaaa}] [${s%aaaa*}]"
q='a*b?c[d]e\f'
echo "5: [${q#*"*"}] [${q##*"?"}] [${q%"["*}] [${q%%"]"*}] [${q#*\\}] [${q%\\*}]"
echo "6: [${q#*\*}] [${q%\?*}] [${q%c\[*}]"
r='xa*'
echo "7: [${r%a\*}] [${r%\**}] [${r%%a*}]"
b='x\y\z'
echo "8: [${b%\\*}] [${b%%\\*}] [${b#*\\}] [${b##*\\}]"
n=$'one\ntwo/three\nfour'
printf '9: [%q] [%q] [%q] [%q]\n' "${n#*$'\n'}" "${n##*$'\n'}" "${n%/*}" "${n%%$'\n'*}"
u='é/ü/ö.txt'
echo "10: ${u##*/} ${u%/*} ${u%.*} ${u#*ü}"
e=
echo "11: [${e#*/}] [${e##*/}] [${e%/*}] [${e%%/*}]"
echo "12: [${f#*}] [${f##*}] [${f%*}] [${f%%*}] [${f#**/}] [${f%/**}]"
a=(p/q/r s/t u)
echo "13: ${a[@]##*/} | ${a[@]%/*} | ${a[*]#*/}"
lit=/b
echo "14: [${f#*$lit}] [${f#*"$lit"}] [${f%"$lit"*}]"
p='*'
echo "15: [${q#*$p}] [${q#*"$p"}]"
c='a{b,c}d'
echo "16: [${c#*"{"}] [${c%","*}] [${c#*,}] [${c%\}*}]"
