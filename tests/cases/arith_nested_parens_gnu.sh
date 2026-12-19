# 2026-12-19 (bugs list 52): inside an unquoted `$(( ))`, `((` is two parentheses, never an arithmetic command:
# `c=$(( ((c << 1) | (c >> 15)) & 0xFFFF ))` was cut at the inner `))` and the rest of the script was read as the
# expression. Quoted, in an assignment, as an argument, in `(( ))` and nested in `$( )`. Expected output: GNU bash 5's.
c=5; echo "1 $(( ((c << 1) | (c >> 15)) & 0xFFFF ))"
c=5; c=$(( ((c << 1) | (c >> 15)) & 0xFFFF )); echo "2 $c"
echo "3 $(( (1 + (2 * 3)) ))"
echo "4 $(( ((1)) + ((2)) ))"
echo "5 $(( ((1 + 2) * (3 + 4)) ))"
x=$(( (2) * ((3)) )); echo "6 $x"
(( y = ((1 + 2) * (3)) )); echo "7 $y"
echo "8 $(( (1)+(2) )) $(echo inner $(( (4) * (5) )))"
echo "9" $(( ((7 & 3)) | ((8)) ))
z=$(( ( (1 + 1) ) * ((2)) )); echo "10 $z"
echo "11 done"
