# 2026-12-08 (bugs list 42): under set -e a failing command stops the pipeline stage it runs in (a stage is a subshell
# that keeps the shell's errexit), unless errexit is ignored where the pipeline stands: a condition, left of && or ||,
# under `!` (errexit_ignored_failure_gnu), inside `$( )` (errexit_command_subst_gnu). Every stage ignored it: the stage
# went on, and the script with it. Expected: GNU bash 5.1 under WSL.
t() { "$BASH" -c "$1" < /dev/null 2>&1; echo "[$1] $?"; }
t 'set -e; echo a | { false; echo inner; }; echo after'
t 'set -e; { false; echo first; } | cat; echo "after ${PIPESTATUS[*]}"'
t 'set -e; { false; echo mid; } | { cat; echo mid2; } | cat; echo "after ${PIPESTATUS[*]}"'
t 'set -e; if echo | { false; echo cond; }; then echo then; fi; echo after'
t 'set -e; echo | { false; echo left; } || echo "or $?"; echo after'
t 'set -e; echo | { false; echo andleft; } && echo and; echo after'
t 'set -e; r=$(echo | { false; echo subst; }); echo "[$r] after"'
t 'set -e; echo x | ( false; echo paren ); echo after'
t 'set -e; f() { false; echo infunc; }; f | cat; echo "after ${PIPESTATUS[*]}"'
t 'set -e; while echo | { false; echo whilecond; }; do break; done; echo after'
t 'set -eo pipefail; { false; echo pf; } | cat; echo after'
t 'set -e; echo | { false || true; echo ortrue; }; echo after'
