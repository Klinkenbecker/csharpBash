# 2026-12-08 (bugs list 42, the fix's own regression, found by procsub): a pipeline stage and a background job inherit
# the ERR trap only with -E (errtrace), as bash's subshells; a stage that is one simple command leaves it to the parent,
# which fires it once for the pipeline's status (a stage of `[[ ]]` or `(( ))` alone fires its own as well under -E, as
# bash's). With stages keeping errexit, a stage fired it for its own `false` (`true | false` printed it twice).
# Expected: GNU bash 5.1 under WSL.
trap 'echo "err:$?"' ERR
echo 1; true | false
echo 2; true | { false; true; }
echo 3; { false; true; } &
wait
set -E
echo 4; true | false
echo 5; true | { false; true; }
echo 6; false | true
echo 7; set -o pipefail; false | true; set +o pipefail
echo 8; { false; true; } &
wait
echo 9; true | (( 0 ))
echo 10; f() { false; true; }; true | f
echo 11; true | [[ a == b ]]
