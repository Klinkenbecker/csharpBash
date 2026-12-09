# 2026-12-08 (bugs list 43): set -e exits after a failing simple command, pipeline, subshell or function call, never
# after a command whose failure it ignores (`!`, a command before && or ||) nor a compound command (brace group, if,
# for, while, case) whose status came from one. Every `!` and such compound commands ended the script. Expected: GNU
# bash 5.1 under WSL.
t() { "$BASH" -c "set -e; $1; echo after" < /dev/null 2>&1; echo "[$1] $?"; }
t '! true'
t '! true | true'
t '{ ! true; }'
t '{ false && true; }'
t 'if true; then ! true; fi'
t '[[ x ]] && ! true'
t 'for i in 1; do ! true; done'
t 'for i in 1 2; do false && true; done'
t 'case x in x) ! true;; esac'
t 'while ! true; do :; done'
t '( ! true )'
t 'f() { ! true; }; f'
t 'f() { false && true; }; f'
t '{ false; }'
t 'if true; then false; fi'
t 'false && true'
t '! false; false'
t 'x=$(! true)'
t '{ ! true; } | cat'
"$BASH" -c 'set -e; { echo hi; } > /nonexistent/x; echo after' < /dev/null 2> /dev/null; echo "[a brace group's redirection fails] $?"
t '! echo | { false; echo negated; }'
