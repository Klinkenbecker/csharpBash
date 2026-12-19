# 2026-12-08 (bugs list 48, reported by the C Parser session): sort's per-key letters as GNU's. A letter this sort does
# not do in-process (g, M, i, R) hands the whole sort on, as its global form does: `-k2,2g` was sorted as text (the
# letter dropped). `b` belongs to the position it follows: after the start it skips the field's blanks before the start
# character counts; after the end, only the end's. Both positions count from the field as it is (`-k2.2,2.4` took
# four characters: the end counted from the start's cut). A letter GNU does not know is refused in its words, 2.
# (bugs list 49) -b, -d and -i apply to the whole line when no -k is given (they did nothing), and i is done in-process.
# Expected: GNU sort 8.32 under WSL, LC_ALL=C; the handed-on lines lose any CR (which sort answers is the machine's).
export LC_ALL=C
t=$(printf '\t')
d=$(mktemp -d) && cd "$d" || exit 1
printf 'a\t10\na\t9\na\t100\nb\t2\n' > s.tsv
printf 'p\tabcdef\nq\tabXdzz\nr\tabcaaa\n' > c.tsv
printf 'p\tabcdZ\nq\tabcdA\n' > tie.tsv
printf 'p\t  zbc\nq\tyac\nr\t xab\n' > cb.tsv
k() { local f=$1; shift; printf '%s: ' "$*"; sort -t "$t" "$@" "$f" 2>&1 | tr -d '\r' | tr '\t\n' ' |'; echo " ${PIPESTATUS[0]}"; }
k s.tsv -k2,2g
k s.tsv -k2,2gr
k s.tsv -k1,1 -k2,2g
k s.tsv -k2,2n
k s.tsv -k2,2 -g
k c.tsv -k2.2,2.4
k tie.tsv -k2.2,2.4
k tie.tsv -k2.2,2.5
k cb.tsv -k2.2b
k cb.tsv -k2.2
k cb.tsv -k2b,2.2b
k cb.tsv -k2,2.2b
k cb.tsv -k2,2b
k cb.tsv -b -k2,2
k c.tsv -k2,2x
k c.tsv -k2x
printf 'a-c\nab\n' > dd.txt; printf ' b\na\n' > bb.txt; printf '\001b\na\n' > np.txt; printf 'x\t\001b\nx\ta\n' > npk.tsv
w() { printf '%s: ' "$*"; sort "$@" | od -An -c | tr -s ' ' | tr '\n' ' '; echo; }
w -d dd.txt
w -b bb.txt
w -bd dd.txt
w -i np.txt
w -t "$t" -k2,2i npk.tsv
cd / && rm -rf "$d"
