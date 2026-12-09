# 2026-12-08 (bugs list 46): `( )`, `$( )`, a pipeline stage and a background job do not run the ERR trap they were
# handed unless -E (errtrace) is on, as bash's subshells; `trap -p` still lists it there, and an ERR trap set inside
# runs; a failing `( )` runs it in the shell around it. It ran in `( )` and `$( )` (into the captured value), and one set
# inside a stage did not run. (Not here: `( (false) )` under -E runs it twice in bash, three times here.) Expected: GNU bash
# 5.1 under WSL.
trap 'echo "err-outer"' ERR
echo "1: [$( trap -p ERR )]"
( echo "2: [$(trap -p ERR)]"; trap -p ERR | sed 's/^/2b: /' )
true | { trap -p ERR | sed 's/^/3: /'; }
( trap 'echo "err-inner4"' ERR; false; true )
true | { trap 'echo "err-inner5"' ERR; false; true; }
x=$(trap 'echo "err-inner6"' ERR; false; true); echo "6: [$x]"
( false; true ); echo "7 done"
x=$(false; echo hi); echo "8: [$x]"
( set -E; false; true ); echo "9 done"
set -E
( false; true ); echo "10 done"
x=$(false; echo hi); echo "11: [$x]"
( ( false; true ) ); echo "12 done"
set +E
( set -E; ( false; true ) ); echo "13 done"
echo 14; (false)
echo 15; (true; false)
set -E
echo 16; (false)
set +E
