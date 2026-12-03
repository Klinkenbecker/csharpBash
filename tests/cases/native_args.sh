# 2026-10-10: a Windows program gets an MSYS-form path at the START of an argument in Windows form, as under
# Git Bash: /c/x -> C:/x (a drive that exists), /tmp/x -> the temp directory. Never a bare /c (cmd /c), never
# inside an argument, never for an MSYS program (Git's usr/bin, which reads /c/x itself); off with
# MSYS_NO_PATHCONV or MSYS2_ARG_CONV_EXCL. Every argument used to reach the program verbatim (`git -C /c/repo`
# failed). 2026-12-03 (the architect: accept by form, normalize to native form, apply): any letter is a drive (no test
# that it exists), the whole path is normalized (`/c/a\b` -> C:/a/b), `/tmp\x` and `/c\x` are accepted. Expected
# output: authored (Windows-specific; GNU bash has no such conversion); values are computed here, so the case does not
# depend on this machine's drives.
show() { cmd.exe /c echo "$@" | tr -d '\r'; }
check() { if [ "$2" = "$3" ]; then echo "$1 ok"; else echo "$1 BAD [$2] want [$3]"; fi; }
tmp=$(cd /tmp && pwd)
# a free letter is one Windows does not list as a drive, not merely one whose root cannot be read: an empty card
# reader (Q:, removable, not ready) is a drive, and the conversion rightly took /q/x for it (2026-10-17)
drives=$(fsutil.exe fsinfo drives 2>/dev/null | tr -d '\r\0')
nd=; for L in q r s t u v w x y z; do U=$(echo "$L" | tr a-z A-Z); case "$drives" in *"$U:"*) ;; *) nd=$L; break ;; esac; done
check drive      "$(show /c/Windows)"            "C:/Windows"
check root       "$(show /c/)"                   "C:/"
check tmp        "$(show /tmp/x)"                "$tmp/x"
check tmp-bare   "$(show /tmp)"                  "$tmp"
check bare-c     "$(show /c)"                    "/c"
check inside     "$(show --file=/c/x)"           "--file=C:/x"   # 2026-11-07: after `=` as Git Bash (native_args_within)
check middle     "$(show x/c/y)"                 "x/c/y"
check unc        "$(show //host/share/x)"        "//host/share/x"
check no-drive   "$(show /$nd/x)"                "${nd^^}:/x"
check backslash  "$(show '/c/a\b')"              'C:/a/b'
check drive-bs   "$(show '/c\a\b')"              'C:/a/b'
check tmp-bs     "$(show '/tmp\x\y')"            "$tmp/x/y"
check list-nd    "$(show /c/x:/$nd/y)"           "C:/x;${nd^^}:/y"
check off        "$(MSYS_NO_PATHCONV=1 show /c/Windows)"              "/c/Windows"
check excl-all   "$(MSYS2_ARG_CONV_EXCL='*' show /c/Windows)"         "/c/Windows"
check excl-pref  "$(MSYS2_ARG_CONV_EXCL='/c/W' show /c/Windows /c/Users)" "/c/Windows C:/Users"
# 2026-10-13: `//x` is Git Bash's escape for a Windows switch: one leading / goes, \ becomes /; two slashes with a
# later / is UNC and kept; a glob or quote character leaves it alone (measured against Git Bash). `cmd //c` started
# an interactive cmd, which waits on standard input (here NUL: the banner instead of `hi`).
check cmd-dbl-c  "$(cmd //c echo hi </dev/null | tr -d '\r')"         "hi"
check dbl        "$(show //c //nologo // ///x)"                       "/c /nologo / //x"
check dbl-bs     "$(show '//a\b\c' '//c\')"                           "/a/b/c /c/"
check dbl-unc    "$(show //c/x //host/share '//a\b/c' ///x/y)"        "//c/x //host/share //a/b/c //x/y"
check dbl-alone  "$(show '//c*' '//c]x' '//c`x')"                    '//c* //c]x //c`x'
check dbl-off    "$(MSYS_NO_PATHCONV=1 show //c)"                     "//c"
check dbl-excl   "$(MSYS2_ARG_CONV_EXCL='//c' show //c //k)"          "//c /k"
# an MSYS program (no conversion) and git (`git -C /c/repo`) are native_args_msys and native_args_git since
# 2026-10-20: without their program they printed "ok" here, passes that could not fail
