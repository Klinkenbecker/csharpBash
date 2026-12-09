# 2026-12-08 (bugs list 47): $BASH_SUBSHELL counts the subshells around the command, as bash's: 0 at the top, one for
# each `( )`, `$( )`, `<( )` and background job, and one for a pipeline stage unless the stage is one simple command or
# a `( )` (which counts its own). It was unset. (Not here: a function called as a stage is 1 in bash, 0 here.) Expected:
# GNU bash 5.1 under WSL.
echo "1 top [$BASH_SUBSHELL]"
( echo "2 paren [$BASH_SUBSHELL]" )
echo "3 subst [$(echo $BASH_SUBSHELL)]"
( ( echo "4 nested [$BASH_SUBSHELL]" ) )
echo "5 subst-paren [$( ( echo $BASH_SUBSHELL ) )]"
true | echo "6 simple stage [$BASH_SUBSHELL]"
true | { echo "7 brace stage [$BASH_SUBSHELL]"; }
{ echo "8 first brace stage [$BASH_SUBSHELL]"; } | cat
echo "9 simple first stage [$BASH_SUBSHELL]" | cat
{ echo "10 brace job [$BASH_SUBSHELL]"; } & wait
echo "11 simple job [$BASH_SUBSHELL]" & wait
( echo x | { read v; echo "13 stage in paren [$BASH_SUBSHELL]"; } )
true | while read l; do :; done; true | ( echo "14 paren stage [$BASH_SUBSHELL]" )
cat <(echo "15 procsub [$BASH_SUBSHELL]")
