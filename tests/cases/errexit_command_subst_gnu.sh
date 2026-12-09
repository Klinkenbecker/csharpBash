# 2026-12-08 (bugs list 44, found fixing 42): -e is off inside `$( )` and backquotes unless `shopt -s inherit_errexit`, as
# bash's (outside POSIX mode): `x=$(false; echo hi)` is hi. It was kept, so the substitution ended at the first failure
# and its empty status ended the script. Expected: GNU bash 5.1 under WSL.
t() { "$BASH" -c "set -e; $1" < /dev/null 2>&1; echo "[$1] $?"; }
t 'x=$(false; echo hi); echo "[$x] after"'
t 'x=`false; echo hi`; echo "[$x] after"'
t 'echo "$(false; echo hi) after"'
t 'x=$(echo a | { false; echo hi; }); echo "[$x] after"'
t 'x=$(set -o | grep errexit); echo "[$x]"'
t 'x=$(false); echo "not here"'
t 'x=$(set -e; false; echo hi); echo "not here"'
t 'f() { echo "$(false; echo in f)"; }; f; echo after'
t 'shopt -s inherit_errexit; x=$(false; echo hi); echo "not here"'
t 'shopt -s inherit_errexit; x=$(set -o | grep errexit); echo "[$x]"'
t 'x=$(false; echo hi); set -o | grep errexit'
