# 2026-11-30 (the architect: "c#bash must map all paths to be 'target appropriate'"; wombat-3a's report): wsl.exe
# hands its command to Linux, so the paths in its arguments arrive in Linux form: /c/x and C#Bash's own C:/x as
# /mnt/c/x, /tmp as the one temp folder's /mnt form, a colon list kept as one (PATH=/usr/bin:/bin stays as it is);
# /dev/null, //x and /usr/bin stay. Its own management options (--import, --export, -l, ...) take Windows paths:
# those are wsl.exe's, a Windows program's. Off with MSYS_NO_PATHCONV, as for a Windows program. Until then wsl.exe got
# Windows form (`PATH=/usr/bin:/bin` arrived as `/usr/bin;/bin`). Expected output: authored (Windows-specific; GNU
# bash has no such conversion); values computed here. A copy of cmd.exe named wsl.exe shows what wsl.exe is handed,
# so no WSL is needed (wsl_arguments_live runs the real one).
check() { if [ "$2" = "$3" ]; then echo "$1 ok"; else echo "$1 BAD [$2] want [$3]"; fi; }
tmp=$(cd /tmp && pwd)
ltmp="/mnt/$(printf %s "${tmp:0:1}" | tr A-Z a-z)${tmp:2}"
d=$(mktemp -d)
cp C:/Windows/System32/cmd.exe "$d/wsl.exe"
show() { "$d/wsl.exe" /c echo "$@" < /dev/null | tr -d '\r'; }
check drive   "$(show /c/Windows)"                           "/mnt/c/Windows"
check own     "$(show C:/Windows 'C:\x\y')"                  "/mnt/c/Windows /mnt/c/x/y"
check tmp     "$(show /tmp/x /tmp)"                          "$ltmp/x $ltmp"
check list    "$(show PATH=/usr/bin:/bin /c/a:/c/b)"         "PATH=/usr/bin:/bin /mnt/c/a:/mnt/c/b"
check within  "$(show --file=C:/a --file=/c/a -I/c/a)"       "--file=/mnt/c/a --file=/mnt/c/a -I/mnt/c/a"
check stay    "$(show /dev/null /usr/bin //c x/c/y 'a;C:/b')" "/dev/null /usr/bin //c x/c/y a;C:/b"
check off     "$(MSYS_NO_PATHCONV=1 show /c/Windows)"        "/c/Windows"
check manage  "$("$d/wsl.exe" --import /c echo /c/Windows < /dev/null | tr -d '\r')" "C:/Windows"
rm -rf "$d" && echo "removed"
