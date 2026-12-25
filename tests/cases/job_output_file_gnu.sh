# 2026-12-25 (bugs list 56): what a background job wrote was lost when the loop, group or function that started it had its output
# in a file and ended first: `for i in 1 2; do (sleep 1; echo $i) & done > f; wait` left f empty; and jobs writing at once
# spoiled each other's lines (53 of 80 arrived, 44 whole). bash forks, so a job keeps its own copy of the descriptor, and all
# of them share its offset. Here each job has its own handle on the file, and everyone writes at its end.
# Expected: GNU bash 5.1 via WSL.
d=$(mktemp -d) && cd "$d" || exit 1
P=C:/Windows/System32/HOSTNAME.EXE; [ "$OSTYPE" = linux-gnu ] && P=hostname
s() { sort "$1" | tr '\n' ' '; }
for i in 1 2 3; do (sleep 0.4; echo "job $i") & done > f; wait; echo "loop: $(s f)"
{ (sleep 0.4; echo x) & } > f; wait; echo "group: $(s f)"
{ (sleep 0.4; echo x >&2) & } 2> f; wait; echo "stderr: $(s f)"
echo first > f; { (sleep 0.4; echo x) & } >> f; wait; echo "append: $(s f)"
{ (sleep 0.4; echo x >&3) & } 3> f; wait; echo "fd 3: $(s f)"
g() { (sleep 0.4; echo x) & }; g > f; wait; echo "function: $(s f)"
{ (sleep 0.4; echo x; echo e >&2) & } > f 2>&1; wait; echo "2>&1: $(tr '\n' ' ' < f)"
{ { (sleep 0.4; echo in) & } > f; echo out; } > g; wait; echo "nested: $(s f)/ $(s g)"
{ (sleep 0.4; $P) & } > f; wait; [ -s f ] && echo "a program's output: there"
{ (sleep 0.4; $P | wc -l | tr -d ' ') & } > f; wait; echo "a pipeline: $(s f)"
{ (sleep 0.4; (sleep 0.4; echo deep) & echo mid) & echo top; } > f; sleep 1.5; echo "a job's job: $(tr '\n' ' ' < f)"
for i in 1 2 3 4 5 6 7 8; do (for j in 1 2 3 4 5 6 7 8 9 10; do echo "line $i $j"; done) & done > f; wait
echo "8 jobs of 10 lines: $(wc -l < f | tr -d ' '), whole: $(grep -c '^line [1-8] [0-9]*$' f)"
{ echo a; (sleep 0.4; echo job) & sleep 0.8; echo b; printf 'c\n' | cat; echo d >&2; } > f 2>&1; wait; echo "taking turns: $(tr '\n' ' ' < f)"
( exec > f; (sleep 0.4; echo job) & echo a; sleep 0.8; echo b ); echo "exec: $(tr '\n' ' ' < f)"
{ (sleep 0.4; echo job >&3) & echo a >&3; sleep 0.8; echo b >&3; } 3> f; wait; echo "fd 3, turns: $(tr '\n' ' ' < f)"
{ sleep 0.4 & } > f; echo later >> f; wait; echo "written meanwhile: $(s f)"
rm f g && echo "nothing holds them"
cd / && rm -rf "$d"
