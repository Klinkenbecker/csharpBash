# strings: the parameter expansions scripts use on paths and text: removal (# ## % %%, by a literal and by a pattern),
# replacement (/ //), substring, length and case, 20 k rounds of 25 expansions; their lengths are summed and the last
# results printed, so a wrong one shows in the output.
p=/home/user/project/src/module/file.name.txt
kv='key=some value with spaces'
s='The quick brown fox jumps over the lazy dog'
n=0
i=0
while [ $i -lt 20000 ]; do
	b=${p##*/}; d=${p%/*}; e=${p##*.}; r=${p%%.*}
	k=${kv%%=*}; v=${kv#*=}
	g=${s#*[aeiou]}; h=${s%%[[:space:]]*}
	t=${s//o/0}; u=${s/quick/slow}; x=${s:4:5}
	up=${s^^}; lo=${up,,}
	n=$((n + ${#b} + ${#d} + ${#e} + ${#r} + ${#k} + ${#v} + ${#g} + ${#h} + ${#t} + ${#u} + ${#x} + ${#lo}))
	i=$((i + 1))
done
echo "strings done: $i $n"
echo "$b|$d|$e|$r|$k|$v|$g|$h|$t|$u|$x|$up|$lo"
