# 2026-11-29 (bugs list 27): the interactive prompt (PS1, PS2) is expanded as bash expands it: its escapes, then $v,
# ${v:-w}, $( ), backticks and $(( )); it expanded only $v and ${v}. $? in the prompt is the last command's status.
# Expected authored from GNU bash 5.1's prompts (via WSL, `bash --norc -i` reading a pipe), with the echo of each input
# line that GNU's readline prints removed: C#Bash's editor does not echo piped input.
show() { printf '%s|\n' "$1"; }
show "$(printf 'exit\n' | PS1='[$(echo hi)|$((1+2))|`echo bt`|${u:-def}|"q"|\\] ' "$BASH" -i --norc 2>&1)"
show "$(printf 'false\nexit\n' | PS1='<$?> ' "$BASH" -i --norc 2>&1)"
show "$(printf 'if true\nthen :; fi\nexit\n' | PS1= PS2='[$(echo two)]' "$BASH" -i --norc 2>&1)"
# bugs list 28: PS1 and PS2 get their defaults only in an interactive shell where they are unset; an empty one stays
# empty, `unset PS1` leaves no prompt, and a non-interactive shell has neither (they were set everywhere, an empty
# one replaced by the default)
show "$(printf 'exit\n' | env -u PS1 "$BASH" -i --norc 2>&1)"
show "$(printf 'unset PS1\nexit\n' | PS1='> ' "$BASH" -i --norc 2>&1)"
show "$(env -u PS1 -u PS2 "$BASH" -c 'echo "[$PS1][$PS2]"' < /dev/null)"
