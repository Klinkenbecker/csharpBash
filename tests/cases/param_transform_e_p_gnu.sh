# 2026-11-29 (bugs list 24, 25 and 26): ${x@E} decodes backslash escapes as $'...' does, and ${x@P} expands the value
# as a prompt string (its escapes, then $v and $( ) as PS1's promptvars); both returned the value as it was. $'\cX' is
# control-X (\c? DEL; a \c before the closing quote stays \c); it was cX. Only escapes whose output is the same on
# every machine (no \h, \u, \w, \$, dates). Bytes shown with od. Expected = GNU bash 5.1 via WSL.
echo '== $'"'"'\cX'"'"; printf '%s' $'\cA|\ca|\c[|\c?|\cz|' | od -An -tx1; printf '%s' $'x\c' | od -An -tx1
x='a\tb\n\\c\x41\101é\e[0m\cA\"'
echo '== @E'; printf '%s' "${x@E}" | od -An -tx1
a=('\t' 'x\ny'); printf '[%s]' "${a[@]@E}" | od -An -tx1
y=3
P='[\\] \a\e \101 \[\] v=$y \$y $(echo hi) \n|'
echo '== @P'; printf '%s' "${P@P}" | od -An -tx1
true; Q='$(false)'; : "${Q@P}"; echo "status after: $?"
