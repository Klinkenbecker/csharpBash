# 2026-11-28 (bugs list 21, a request of 2026-11-27): sed's `e COMMAND` (its output before the line), `e` alone (the
# line run, its output replacing it) and `s///e`, as GNU sed 4.8; the command runs in a child shell: an exported
# variable reaches it, an unexported one does not, and its assignments and `cd` stay its own. Expected = GNU via WSL.
d=$(mktemp -d) && cd "$d" || exit 1
printf 'a\nb\n' | sed '/b/e echo X'
printf 'a\necho Y\n' | sed '2e'
printf 'x\n' | sed 's/x/echo Z/e'
printf 'a\nb\n' > t.txt; sed -i '/b/e echo X' t.txt; cat t.txt
printf 'a\n' | sed '1e echo one; echo two'
printf 'a\n' | sed 'e printf "no-newline"'
v=outer; export E=exported; printf 'a\n' | sed '1e echo "[$v][$E]"; v=changed; cd /'
[ "$(pwd -P)" = "$(cd "$d" && pwd -P)" ] && echo "after: $v, still in the folder"
cd / && rm -rf "$d"
