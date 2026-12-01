# 2026-11-30 (the architect: "c#bash must map all paths to be 'target appropriate'"; wombat-3a's report): the real
# wsl.exe, as wsl_arguments shows what it is handed. Its command's paths arrive in Linux form (/c/x and C:/x as
# /mnt/c/x; `--cd /c/x` works; a file C#Bash writes in /tmp is the file WSL reads); `env -i PATH=/usr/bin:/bin sh`
# finds sh (it was "env: 'sh': No such file or directory", 127: the list arrived as /usr/bin;/bin). Its environment
# keeps Windows form: WSLENV's /p gives Linux form itself, a name without /p arrives as C#Bash gave it (the
# architect's "yes", 2026-11-30). Expected output: authored (Windows-specific); SKIP without a working WSL.
check() { if [ "$2" = "$3" ]; then echo "$1 ok"; else echo "$1 BAD [$2] want [$3]"; fi; }
w=C:/Windows/System32/wsl.exe
export WSLENV=
if [ ! -x $w ] || ! $w -e true < /dev/null > /dev/null 2>&1; then echo "SKIP: no working WSL here"; exit 0; fi
check echo   "$($w -e echo /c/Windows C:/Windows < /dev/null)"                 "/mnt/c/Windows /mnt/c/Windows"
check cd     "$($w --cd /c/Windows -e pwd < /dev/null)"                       "/mnt/c/Windows"
check path   "$($w -e env -i PATH=/usr/bin:/bin sh -c 'echo "$PATH"' < /dev/null 2>&1)" "/usr/bin:/bin"
f=/tmp/wsl_arguments_live.$$; echo hi > $f
check tmp    "$($w -e cat $f < /dev/null)"                                    "hi"
rm -f $f
check env-p  "$(FOO=/c/x WSLENV=FOO/p $w -e sh -c 'echo "$FOO"' < /dev/null)" "/mnt/c/x"
check env    "$(FOO=/c/x WSLENV=FOO $w -e sh -c 'echo "$FOO"' < /dev/null)"   "C:/x"
