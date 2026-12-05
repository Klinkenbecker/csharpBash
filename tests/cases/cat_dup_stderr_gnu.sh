# 2026-12-04 (bugs list 39, found by C#Bash's session): `cat ... >&2` writes to stderr, as GNU; C#Bash's cat (a byte
# builtin) wrote to stdout, since `1>&2` moved stdout's text writer but not its raw byte stream: `cat >&2 <<EOF` usage
# messages came out on stdout. stdout and stderr each go to a file of their own (inside `$( )` the bug did not show:
# a capture takes text). Expected = GNU bash 5.1 via WSL.
d=$(mktemp -d) && cd "$d" || exit 1
printf 'f\n' > f
show() { echo "$1: out [$(cat o.txt)] err [$(cat e.txt)]"; }
{ cat f >&2; } > o.txt 2> e.txt; show 1
{ cat f 1>&2; } > o.txt 2> e.txt; show 2
{ cat >&2 <<EOF
heredoc
EOF
} > o.txt 2> e.txt; show 3
{ exec 3>&2; cat f >&3; } > o.txt 2> e.txt; show 4
{ cat f 2>/dev/null >&2; } > o.txt 2> e.txt; show 5
{ printf 'p\n' | cat >&2; } > o.txt 2> e.txt; show 6
{ cat f >&2 | cat; } > o.txt 2> e.txt; show 7
cd / && rm -rf "$d"
