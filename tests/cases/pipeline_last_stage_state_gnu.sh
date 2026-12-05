# 2026-12-04 (the hot-path review, his "go"): a pipeline's last stage runs on the shell's own thread (one thread start
# fewer); it is still a subshell, so the shell's directory, variables, output and statuses are as bash leaves them.
# Expected = GNU bash 5.1 via WSL.
d=$(mktemp -d) && cd "$d" || exit 1
here=$PWD
echo a | { read v; cd /; x=last; }
echo "1: [$v] [$x] $([ "$PWD" = "$here" ] && echo same-dir)"
printf 'p\n' | cat; echo "2: after"
f() { echo in-f; }; echo z | f | cat; echo "3: $?"
echo 1 | (exit 3); echo "4: $?"
true | false; echo "5: $? ${PIPESTATUS[*]}"
echo x | { exec 3>&1; echo y; }; echo "6: ok"
out=$(echo q | tr q r); echo "7: $out"
{ echo s | cat; } > f.txt; echo "8: $(cat f.txt)"
echo e | { cat >&2; } 2>/dev/null; echo "9: stderr ok"
echo 1 | { echo 2 | { read w; echo "inner $w"; }; }; echo "10: nested done"
for i in 1 2 3; do echo $i | cat; done | tr '\n' ' '; echo "11: loop"
echo "12: $(echo a | cat | cat | cat)"
cd / && rm -rf "$d"
