# 2026-12-03 (bugs list 37, found by C#Bash's session): nocasematch does not change pattern removal (# ## % %%), as
# GNU; C#Bash ignored case there (s=ABC: ${s#a} gave BC). It still applies to case, [[ ]] and ${s/p/r} (controls).
# Expected = GNU bash 5.1 via WSL.
shopt -s nocasematch
s=ABC
echo "1: ${s#a} ${s##a*} ${s%c} ${s%%*c} ${s#*b} ${s%b*} ${s#"a"} ${s%[c]}"
echo "2: ${s/b/x} ${s//B/y} ${s/#a/x} ${s/%c/x}"
[[ $s == abc ]] && echo '3: match' || echo '3: no match'
case $s in abc) echo '4: match';; *) echo '4: no match';; esac
a=(ABC aBc)
echo "5: ${a[@]#a} ${a[@]%C}"
shopt -u nocasematch
echo "6: ${s#a} ${s/b/x}"
