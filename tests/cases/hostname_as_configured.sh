# 2026-11-29 (bugs list 23): the host name is the configured one, as Windows' hostname.exe and msys print it (gethostname),
# never the NetBIOS name (upper case, at most 15 characters) and never case-folded: hostname (it lower-cased that name),
# hostname -s, uname -n (it printed the NetBIOS name), a new shell's $HOSTNAME (lower-cased) and the prompt's \h and \H.
# Self-checking against this machine's own hostname.exe, so the expected output is the same on every machine.
w=$(C:/Windows/System32/HOSTNAME.EXE)
check() { if [ "$2" = "$w" ]; then echo "$1: as configured"; else echo "$1: '$2', configured '$w'"; fi; }
check hostname "$(hostname)"
check "hostname -s" "$(hostname -s)"
check "uname -n" "$(uname -n)"
check HOSTNAME "$(env -u HOSTNAME "$BASH" -c 'echo "$HOSTNAME"' < /dev/null)"
check 'prompt \h' "$(printf 'exit\n' | env -u HOSTNAME PS1='\h' "$BASH" -i --norc 2>&1)"
check 'prompt \H' "$(printf 'exit\n' | env -u HOSTNAME PS1='\H' "$BASH" -i --norc 2>&1)"
