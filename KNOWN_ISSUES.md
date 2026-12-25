# C#Bash: known issues

**This copy:** the repository's (the installer replaces this line with the build it installs).

Every C#Bash release installs this file as `%USERPROFILE%/.bash/KNOWN_ISSUES.md`, beside `unserviced.jsonl` (this
machine's log of every request C#Bash, or a program in .bash/bin, refused). An issue is a possible bug, being worked on. Where C#Bash differs from
bash by Windows' limits or by design, each with the way that works, is [KNOWN_LIMITATIONS.md](KNOWN_LIMITATIONS.md),
installed beside it. It describes the build named above; the last line of `bash --version` names the build you are
running. The latest copy: https://github.com/Klinkenbecker/csharpBash/blob/main/KNOWN_ISSUES.md.
Report a new issue, with the build, as a GitHub issue.

## Open: wrong answers, being worked on

- **What a background job writes after its pipeline stage or `$( )` has ended is lost** (found 2026-12-25): `{ (sleep 1; echo late) &
  echo now; } | cat` prints `now` alone, and so does `$( ... )`; bash's waits for the job and prints both. Until then: `wait` before
  the closing brace or parenthesis.
- **`cat` from a serial port wrote nothing** (reported 2026-12-25, seen once): `cat //./COM14 > file` with 512 bytes a second
  arriving. Being looked into. Until then: read the port with a program of its own.
- **`grep` of a device by name** (found 2026-12-25): `grep x //./pipe/name` says "Stream does not support seeking". Until then:
  `cat //./pipe/name | grep x`.

## Requested, not built yet

Things C#Bash does not do yet that have been asked for, with how often, and the way until then. An entry moves to
the fixed list when it is built, or to KNOWN_LIMITATIONS, "Not available", if it is decided against. An entry that KNOWN_LIMITATIONS already lists under "Not available" keeps its way there until it is built.

- **`BASH_EXECUTION_STRING`** (noticed missing 2026-11-22, asked for 2026-11-25): bash sets it to the text given with `-c`;
  C#Bash leaves it unset, so a command cannot read back exactly how it was started. Until then: none.
- **jq's `def` and `foreach` in the in-process jq** (asked for by 2026-11-07, and again 2026-11-17): today they go to a full jq through
  the fallback chain (WSL's, when the chain has it; KNOWN_LIMITATIONS has the way without one).
- **jq's `todate` in the in-process jq** (asked for once, 2026-11-26): epoch seconds as an ISO time. Today it goes to
  a full jq through the fallback chain.
- **`coproc`** (asked for once, 2026-11-22): a two-way pipe to a child. It parses, and running it says it is not
  available (KNOWN_LIMITATIONS, "Not available").
- **`sort -g` and `-M` in-process** (asked for once, 2026-12-10), with their per-key forms (`-k2,2g`): today they go to
  the next `sort` on the fallback chain, which on a PATH holding an old Windows build of sort writes CRLF lines and
  checks less (it takes `-gM`). Until then: pipe through `tr -d '\r'`, or sort with awk.

## Fixed in build 1254 (first released as hg-1255), since hg-1241 (build 1236)

- **1254:** The output of a background job was lost when the loop, group or function that started it had its output in a file
  and ended first (found 2026-12-25): `for i in 1 2; do (sleep 1; echo $i) & done > f; wait` left f empty. Jobs writing to one
  file at once spoiled each other's lines. Each job now has its own handle on the file, and all write at its end.

- **1249:** Ctrl+C did not stop a script that was waiting for the keyboard (found 2026-12-25; in builds 1219 and 1236): `read`
  or `cat` in a script run in a console window waited on, and its INT trap did not run. It ends with 130, or the trap runs.
- **1249:** `timeout` did not stop a built-in command that was waiting for input, or for room in a full pipe (reported 2026-12-25):
  `sleep 60 | timeout 2 cat` took 60 s; `grep`, `sort`, `awk` and the other text commands alike, and a named pipe or a device
  read by name. The wait itself is ended now, and so is that of a background job killed while it waits (status 143; it
  went on until its input ended).

## Fixed in build 1236 (first released as hg-1241), since hg-1229 (build 1219)

- **1236:** `wait` after `kill` or `pkill` gave 255 for a Windows program (found 2026-12-24), where bash gives 128 plus the
  signal: 143 for TERM, 137 for KILL. A `( ) &` job gave 143 whatever the signal. A program that ended by itself keeps
  its own status.

- **1236:** `pkill -0` ended the programs it matched (found 2026-12-24). It now only says whether there are any, as in
  procps: 0 or 1.

## Fixed in build 1219 (first released as hg-1229), since hg-1197 (build 1191)

- **The installer, answering yes to `Add ... to your PATH?`** (found 2026-12-23; the default answer is no): if your user
  PATH held entries with `%variables%` (such as `%USERPROFILE%/bin`), it was written back in a form Windows does not
  expand, so those entries stopped working; a PATH that could not be read would have been replaced. Every installer up
  to hg-1197 has this. The new one keeps the form, but does not repair a PATH already changed: open Path in Windows'
  "Edit environment variables for your account" and replace each `%variable%` in it with the folder it stands for.

- **1206:** Ctrl+C in a console did not reach a script as an interrupt (reported 2026-12-19): Windows ended
  the shell wherever the Ctrl+C landed, so `trap ... INT` never ran in a script, and a loop running a program inside
  `$( )` could go on after Ctrl+C (about 1 run in 12). A script now gets Ctrl+C as the interactive shell does: the
  INT trap runs, or the script stops at its next check with 130, as bash.

## Fixed in build 1191 (first released as hg-1197), since hg-1153 (build 1151)

- **1191:** `read -t` did not time out on a console (reported 2026-12-19): `read -r -t 1 -s -n 1 key` in a
  script run in a console window waited for a key with no limit, and `-n` waited for Enter. With -t or -n a console is now
  read key by key, as bash reads a terminal: -t gives up with 142 and keeps what was typed, -n takes its keys at once,
  -s does not echo them.

- **1184:** `$(( ))` unquoted ended at an inner `))` (reported 2026-12-19): `c=$(( ((c << 1) | (c >> 15)) &
  0xFFFF ))` was cut there and the rest of the script read as the expression ("syntax error", or "unexpected end of
  file"). Inside `$(( ))`, `((` is now two parentheses, as in bash.

- **1180:** `read -t` did not time out on a pipe (reported 2026-12-19): `sleep 4 | (read -t 1 k; echo $?)`
  waited until the writer ended and returned 1. It now gives up at the timeout with 142, as bash does, keeps what it
  read so far, and loses nothing a later read wants; `-t 0` reads nothing and says whether input is waiting; a timeout
  bash does not accept is refused in its words. A console is timed from 1191 (above). `<( )` is a file that is complete
  before `read` starts (KNOWN_LIMITATIONS).

- **1158:** `sort` dropped a key's `g`, `M`, `i` or `R` (found 2026-12-10): `sort -t "$t" -k2,2g` sorted field 2 as text.
  A key's letters now follow GNU's: `g`, `M` and `R` hand the sort on (as `-g`, `-M` do), `i` is done here; `b` belongs
  to the position it follows (`-k2,2b` no longer skips the start's blanks); a start and an end in one field both count
  from the field (`-k2.2,2.4` took four characters); a letter GNU does not know is refused in its words (status 2).

- **1158:** `sort -b`, `-d` and `-i` did nothing without `-k` (found 2026-12-10): the whole line was compared as it was.
  They now apply to it, as in GNU.

## Fixed in build 1151 (first released as hg-1153), since hg-1140 (build 1129)

- **1151:** `shopt -s lastpipe` was accepted and changed nothing. In a script it now runs a pipeline's last stage in
  the shell itself, as bash's: `echo a | read v` sets `v`, a `while read` loop's variables and a `cd` stay, and `exit`,
  `return`, `break` and `continue` there act on the shell. At the interactive prompt it does not apply (job control is
  on there: KNOWN_LIMITATIONS).

- **1150:** `$?` in an EXIT trap after `exit N` was the status before `exit` (found 2026-12-08): `trap 'echo $?' EXIT;
  exit 5` printed 0, in a script, `bash -c`, `( )` and `$( )`. It now prints 5, as bash's.

- **1150:** `( )` and `$( )` ran the ERR trap they were handed without `set -E` (found 2026-12-08): `trap 'echo err'
  ERR; ( false; true )` printed `err`, and `x=$(false; echo hi)` put it into `x`. As in bash, a subshell, pipeline stage
  or background job now runs it only under `set -E` (`trap -p` still lists it there, and one set inside runs), and a
  failing `( )` runs it in the shell around it.

- **1150:** `$BASH_SUBSHELL` was not set (found 2026-12-08). It is now 0 at the top and one more inside each `( )`,
  `$( )`, `<( )`, background job, and pipeline stage that is not one simple command, as bash's (a function called as a
  stage is 1 in bash, 0 here).

- **1149:** `set -e` did not stop a pipeline's stage (found 2026-12-08): `set -e; echo a | { false; echo inner; }; echo
  after` printed `inner` and `after`. A failing command now stops the stage it is in, as in bash, unless `set -e` is
  ignored where the pipeline stands (an `if` or `while` condition, before `&&` or `||`, under `!`, inside `$( )`). A
  stage, or a background job, now has the ERR trap only under `set -E`, as in bash.

- **1149:** `set -e` ended the script after a failure it ignores (found 2026-12-08): `! true` (also `! true | true`),
  and a brace group, `if`, `for`, `case` or `&&` list whose status came from one (`{ false && true; }`, `if true; then
  ! true; fi`, `[[ x ]] && ! true`). It now goes on from each, as bash does; it still exits after a failing subshell or
  function call, and when a brace group's own redirection fails.

- **1149:** `$( )` and backquotes kept `set -e` (found 2026-12-08): `x=$(false; echo hi)` ended the substitution at
  `false`, and then the script. Inside them `set -e` is now off, as in bash, unless `shopt -s inherit_errexit`.

- **1148:** `timeout -s` took a signal it does not know (found 2026-12-08): `timeout -s BOGUS 1 sleep 5` ran the
  command and stopped it as TERM would, 124. It now refuses it as GNU's does (`timeout: 'BOGUS': invalid signal`, 125)
  and runs nothing; it takes what GNU's takes: 0-64 but 32 and 33, a name in any case with or without `SIG`, `EXIT`,
  `IOT`, `CLD`, `POLL`, and `RTMIN+N` or `RTMAX-N` within the real-time range.

- **1147:** the status `timeout` gives when it stops the command itself now stands for the signal named, as GNU's
  (found 2026-12-04): `timeout -s KILL 1 sleep 5` (`sleep` is built in; a function the same) gave 124, now 137 (124
  with `-f`, as GNU's); with `-p` every signal gave 143, now 128 + the signal (KILL 137, INT 130, HUP 129), also for a
  program stopped under `-f`.

## Fixed in build 1129 (first released as hg-1131), since hg-1122 (build 1121)

- **1129:** `cat ... >&2` (also `1>&2`, `cat >&2 <<EOF`, `>&3` after `exec 3>&2`) wrote to stdout, not stderr, unless
  stdout was being captured by `$( )` (found 2026-12-04): a usage message sent to stderr came out on stdout. It now
  goes to stderr, as in bash.

- **1129:** a pipeline costs one thread start fewer: its last stage runs on the shell's own thread (still in a
  subshell of its own, as bash's). `a | b` of builtins is about 40 % faster; a five-stage pipeline about 17 %.

- **1124:** under `ulimit`, a program started detached (`setsid`, `nohup`, or `&` in a script that another C#Bash
  runs) escaped the limits, and a nested C#Bash's `ulimit` showed `unlimited` though its programs were held. A nested
  shell now reads the limits it was started under: it shows them, cannot raise them (as bash's hard limit), and holds
  its own programs to them; a detached program keeps them and still outlives the shell.

## Fixed in build 1121 (first released as hg-1122), since hg-1104 (build 1102)

- **1121:** `ulimit` (asked for 2026-12-01): `ulimit -v` (memory, KiB) and `ulimit -t` (CPU seconds) now hold the
  programs a script starts to those limits, as bash's; a program that runs out of CPU time ends with status 137, as
  under bash. `ulimit -a` shows the two. KNOWN_LIMITATIONS has what differs from bash.

- **1119:** a path in a Windows program's argument is now taken by its form and handed over whole in Windows form:
  `/c/x\y` reaches it as `C:/x/y` (it was `C:/x\y`), `/q/x` as `Q:/x` whether or not Q: exists (it was left as typed),
  and `/tmp\x` and `/c\x` are converted too (they were left). `MSYS_NO_PATHCONV` and `MSYS2_ARG_CONV_EXCL` still turn it
  off (KNOWN_LIMITATIONS has the trap: a sed address `/a/d` for a Windows build of sed).

- **1114:** `timeout -p` (`--preserve-status`) gave 255 when `timeout` had to stop the command, not the status the
  signal leaves: 137 after `-s KILL` or `-k`, 143 after TERM (found 2026-12-03). It now gives those, as GNU's.

- **1114:** `timeout --foreground` stopped the command's descendants too, and gave 137 after `-s KILL`; it now stops
  the command alone, as GNU's and POSIX's ("Only time out the utility itself, not its descendants"), with status 124.
  `-f` is now taken as its POSIX name (it went to another `timeout`, which refused it); `-p` already was.

- **1110:** with `shopt -s nocasematch`, pattern removal ignored case: `s=ABC` gave `BC` for `${s#a}`, `AB` for
  `${s%c}`, `C` for `${s#*b}` (found 2026-12-03). As in bash, `nocasematch` now applies to `case`, `[[ ]]` and
  `${s/p/r}` only, and `#`, `##`, `%`, `%%` give `ABC`.

- **1110:** removing a `*LIT` prefix or a `LIT*` suffix (`${f##*/}`, `${f%.*}`, `${s#*=}`, `${s%%:*}`, LIT with no
  pattern character of its own) tried a match for every prefix or suffix of the value, so its time grew with the square
  of the value's length: `${f##*/}` took about four times bash's, and `${s#*LIT}` over a 1.4 MB value ran for hours.
  Each is now one search for LIT. Other patterns still try each prefix or suffix, as bash does.

- **1108:** a pattern's end, and a regular expression's `$`, also matched before a final newline (found 2026-12-03),
  so a value ending in a newline matched as if the newline were not there: `[[ $'abc\n' == a*c ]]` and `case` with
  `a?c` matched; with `s=$'aold\nb'`, `${s##*old}` gave `b` (bash: a newline, then `b`); `${v%a?}` and `${v/%a?/Z}`
  changed `v=$'ab\n'`; `[[ $'a\n' =~ ^a$ ]]` matched; and `a$` matched `a` and a newline in awk (`~`, `sub`), sed
  (after `N`), `grep -z` (also `-E`, `-P`, `-x`) and `expr`. Each now matches only at the very end, as bash, gawk, GNU
  sed, grep and expr do. sed's `M` flag on an address (`/a$/M`) now works too; it was read and ignored.

## Fixed in build 1102 (first released as hg-1104), since hg-1088 (build 1083)

- **1102:** on a Windows where WSL is not set up (no Linux distribution installed, as on a fresh machine), a command
  found nowhere printed wsl.exe's own "install WSL" help, garbled, and gave status 1 (found 2026-12-02 on a clean
  install). The WSL step is now used only when WSL has a distribution, so such a command is "command not found", 127.

- **1093:** `timeout` did not stop a running `awk` (C#Bash's own): a long loop ran to its end and printed, then gave
  124, and `timeout 2 awk 'BEGIN{while(1) n++}'` never ended (found 2026-12-01). awk now stops at the deadline, in any
  loop or between input records, with no output and status 124, as GNU's `timeout` stops gawk. Ctrl+C stops it the same
  way.
- **1096:** `timeout` did not stop C#Bash's own tools reading a pipe from another command, nor a `sed` branch loop or
  jq's `range`: `yes | timeout 1 wc -l` never ended, and the same for `cat`, `sort`, `grep`, `md5sum` and the rest
  (found 2026-12-01). They now stop at the deadline, quietly: the command feeding them gets a broken pipe (141) and
  `timeout` gives 124 (143 with `--preserve-status`), as GNU's.
- **1097:** `seq` stopped at 10,000,001 numbers without a word (`seq 1 20000000 | wc -l` gave 10000001), wrote nothing
  until it had made them all (`seq 1 100000000 | head -1` took 1.7 s), took a negative number for an option (`seq -w -5
  5` printed 1 to 5), padded `-w` without counting the sign, and took decimals from LAST (`seq 1.5` printed 1.0) (found
  2026-12-01). It now writes as it goes and gives GNU's output for each.

- **1091:** a glob ending in `*/` (directories only) stayed as typed when the folders before it came from an
  expansion or a quoted part holding a `.` or `-`: `echo "$R"/*/` with `R=F:/TEMP/a-b` printed `F:/TEMP/a-b/*/`
  (found 2026-12-01; since build 851). It now lists the directories, as GNU bash does.

## Fixed in build 1083 (first released as hg-1086), since hg-1062 (build 1060)

- **1083:** `wsl` got the paths in its arguments in Windows form, as any Windows program does (asked for 2026-11-29):
  `wsl -e env -i PATH=/usr/bin:/bin sh -c 'echo ok'` said "env: 'sh': No such file or directory", the list having
  arrived as `/usr/bin;/bin`. The command `wsl` runs now gets them in Linux form: `/c/x` and `C:/x` as `/mnt/c/x`,
  `/tmp` as the temp folder's `/mnt/...` path, a colon list kept as one. `wsl`'s own management options (`--import`,
  `--export`, ...) keep Windows form, and so does its environment (`WSLENV`'s `/p` converts a name itself). A tool the
  fallback chain runs in WSL takes the same rule, `/f/x` too (it converted only `F:/x`).
- **1064:** `timeout` stopped the command and everything under it at once, whatever signal `-s` named (found
  2026-11-29), so a console program's Ctrl+C handler never ran. It now sends Ctrl+Break for any signal but KILL (to the
  command's own process group: KNOWN_LIMITATIONS has why), so a program that handles it can finish cleanly; `-k` sends
  KILL that long after; and KILL, from `-s KILL` or `-k`, gives status 137, as GNU's (it gave 124).

## Fixed in build 1060 (first released as hg-1062), since hg-1020 (build 999)

- **1060:** the interactive prompt expanded only `$var` and `${var}` (found 2026-11-29): `PS1='[$(echo hi)] '` showed
  `[$(echo hi)] `. `PS1` and `PS2` now expand as bash's: escapes, then `${v:-w}`, `$( )`, backticks and `$(( ))`. And
  `PS1`/`PS2` were set in every shell, an empty one replaced by the default: now, as in bash, they get their defaults
  only in an interactive shell where they are unset, an empty one shows no prompt, and a non-interactive shell has
  neither, so `[ -z "$PS1" ] && return` in a start file works.
- **1059:** `${x@E}` and `${x@P}` returned the value as it was (found 2026-11-29). `@E` now decodes backslash escapes as
  `$'...'` does, and `@P` expands the value as a prompt string: its escapes, then `$v` and `$( )`. And `$'\cA'` was the
  two characters `cA`: `\cX` is now control-X (`\c?` is DEL), as in bash.
- **1058:** the host name was the Windows NetBIOS name (found 2026-11-29): `hostname` and `$HOSTNAME` printed it in lower
  case, `uname -n` and the prompt's `\h` and `\H` in upper case, so a machine configured as `MYHOST` showed `myhost` and
  one configured as `myhost` showed `MYHOST`. All of them now print the host name as configured, as Windows'
  `hostname.exe` does.
- **1038:** an invalid option that is itself `-` lost its character in the message (found 2026-11-29): `grep -x-` said
  `grep: invalid option -- ''`. It now says `-- '-'`, as GNU's tools do, in every in-process tool; the status was
  already right.
- **1030:** `cal` read only `cal MONTH YEAR` (found 2026-11-24): `cal 2025`, `cal -y 2025` and `cal --bogus` printed this
  month, status 0. It now works as Ubuntu's `cal` (ncal 12.1.7): `cal YEAR` and `-y` print the whole year, three months
  across; `-3` the months around one; each month is 22 columns with six week rows; an invalid month or option is
  refused with status 64; `-j`, `-m`, `-A`, `-B` and `-d` go to the fallback chain.
- **1026:** `sed`'s `e` command was not built in (asked for 2026-11-27): `sed '/b/e echo X'` was handed on to the next
  `sed` on PATH, which might lack `-i` or `e` itself. `e COMMAND` (its output before the line), `e` alone (the line run,
  its output replacing it) and `s///e` now work as GNU sed 4.8's; the command runs in a child shell, so an exported
  variable reaches it, an unexported one does not, and its assignments and `cd` stay its own.

## Fixed in build 999 (first released as hg-1001), since hg-905 (build 885)

- **999:** `tr` read an option after its first operand (found 2026-11-27): `tr a -d` deleted `a`, where GNU's maps it to
  `-`, and a third operand, or a second with `-d` alone, was taken silently. Every word after the first operand is now
  an operand, with GNU's operand errors in its words (`tr: extra operand 'x'`, the second and third lines). And `tr -s`
  with two sets squeezes a run of any character of the second set after translating, as GNU's: `tr -s a b` of `aab`
  gives `b` (it gave `bb`).
- **997:** `> /dev/stdin` when stdin is a pipe or a here-document said "No such file or directory".
  It is now refused as Windows must: "Permission denied", status 1 (KNOWN_LIMITATIONS); a file and
  /dev/null are written since 982.
- **996:** an option no version of a tool has was handed on to another tool on the chain:
  `grep -m1 -F "- x" f` reads `- x` as options, and an older grep on PATH answered `invalid option -- m`, blaming a
  valid option; others answered in their own words with status 255. A short option that is no letter or digit is now
  refused by C#Bash in GNU's words and status, tool by tool (`grep: invalid option -- ' '`, its usage line and hint,
  2), and never handed on; sed gives its usage line, where GNU prints its whole usage. unzip is not affected (Info-ZIP's
  has `-$`, `-:` and `-^`). Use `-e "- x"` for a pattern that starts with `-`.
- **993:** inside `while read ...; do prog; done << EOF` (or `<<<`), the first native program the loop started took
  the whole rest of the document, though it read none of it, so the loop ran once, with no error.
  A program now leaves what it does not read to the loop, as a
  bash child shares the document's pipe, also inside `$( )`, a function or a pipeline stage; one that reads it all
  still takes it all.
- **992:** a program given a here-document or here-string over 65,536 bytes got it through a pipe (found
  2026-11-27), so `bash -c '[ -f /dev/stdin ]' <<< "$big"` was false. It now gets a temporary file, deleted when the
  program closes it, as GNU bash 5.1 hands it over; a smaller one still goes through a pipe.
- **990:** `cp --preserve=LIST` kept the modification time whatever the list said (found 2026-11-27). The time is
  now kept only for `-p`, `-a`, a bare `--preserve`, or a list naming `timestamps` or `all`, as GNU's;
  `--preserve=links`, `--preserve=mode` and `-d` stamp the copy now, and `--no-preserve` takes it back in the order
  given (`--no-preserve=timestamps -p` keeps it). For files and folders alike.
- **989:** `shopt -s login_shell` turned the option on, and `shopt -u login_shell` off; Claude
  Code's shell snapshot runs `shopt -s login_shell`, so every Claude Code command reported a login shell. The option
  says how the shell was started: setting or unsetting it, or `-O login_shell`, is ignored with status 0, as GNU's.
- **985:** `mv` of a folder to another drive whose source could not all be removed said only `cannot move 'SRC' to
  'DST'`, not that a full copy was left (found 2026-11-24), and a read-only file in it stopped the removal. It now
  removes the source as `rm -rf` does after the copy: a read-only file goes (GNU removes a write-protected one), and
  each entry that cannot go is named, `mv: cannot remove 'SRC/dir/x': Permission denied`, status 1, as GNU's.
- **982:** `/dev/stdin`, `/dev/stdout`, `/dev/stderr` and `/dev/fd/N` now test as what the descriptor is:
  `-p` is true on a pipe (a pipeline, a pipe into `bash -c`, `$( )`, a here-document or here-string up to
  65,536 bytes), `-f` and `-s` on a file (`< f`, `exec 0< f`, `<&3`, `/dev/fd/3`), `-c` on /dev/null. They were false
  for all but `-c`, as in Git® Bash 4.4 (PortableGit's bash); GNU bash 5.1's answers now. And `> /dev/stdin` (or `/dev/fd/0`) writes to what
  stdin is: /dev/null, or the file itself, emptied by `>` and appended to by `>>`, also from a
  program and inside one, and `cmd < f > /dev/stdin` writes `f`; it was "No such file or directory" whatever stdin was.
- **979:** `cp -a` did not keep hard links within what it copied (found 2026-11-22): two names of one file became two
  separate files. Two names of one source file met in one `cp` now become two names of one copy, as GNU's `-a` does
  (it implies `--preserve=links`); `-d`, `--preserve=links` and `--preserve=all` keep them too, and `-a`, `-d`,
  `--preserve` and `--no-preserve` apply in the order given, as GNU's (`--no-preserve=links -a` keeps links). A link to
  a file outside the copy, `-R`, `-p` and two separate `cp` calls still give separate files, as in GNU.
- **954:** a folder named before `PATH` in `unix-tools` was searched ahead of the shell's own folder, so a nested
  `bash` or `sh`, and any program in `%USERPROFILE%/.bash/bin`, could be another folder's (with
  `unix-tools = F:/x;PATH`, `bash -c` ran `F:/x`'s bash). The shell's own folder now comes first, before every step of
  the chain; a name only the folder has still runs from it. **956:** the same held when a script reordered PATH
  (`PATH="/x:$PATH"` with a `bash` in `/x` ran `/x`'s): the shell's own folder now comes first whatever PATH says.
- **963:** under Claude Code `$TMP` and `$TEMP` read `C:\Users\me\AppData\Local\Temp`, as Claude Code exports them before every command, and
  a backslash path broke `case`, `[[ == ]]`, `${f#$TMP/}`, `sed` and JSON. A Windows path assigned to `TMP`, `TEMP` or
  `TMPDIR` is now stored with forward slashes.
- **940:** one temp folder. `/tmp`, `$TMP`, `$TEMP` and `$TMPDIR` now all name the same folder, with forward slashes
  (under Claude Code from 963):
  they arrived in up to
  three spellings (`C:\Users\me\AppData\Local\Temp`, `C:/Users/me/AppData/Local/Temp`, `/c/Users/me/AppData/Local/Temp`), and a shell started with `TMP=/tmp/x TEMP=/tmp/y`
  took another folder as its /tmp than the shell that started it (found 2026-11-16). A C#Bash started from C#Bash
  keeps its parent's folder, whatever is given for it; any other program gets what is given. `mktemp` ignored a
  `TMPDIR` set in the shell, per command or exported; it now uses it, as GNU's does.
- **937:** `grep` with a bounded repeat around a literal, such as `grep -o -E '.{0,300}"unsigned", "invalid".{0,200}'`,
  was many times slower than GNU grep (6.2 s against 46 ms on a 3 MB file, past 120 s on 36 MB):
  every line was tried from every position. A line that lacks a literal every match must contain is now passed over
  before the pattern is tried, as GNU grep does: on a 3 MB file 0.08 s, where it was 1.5 s (GNU grep 3.1: 0.08 s). A
  line that holds the literal is still matched the slow way, so a pattern whose literal is on most lines gains nothing.
- **934:** `%USERPROFILE%/.bash/help.json` written by the builds of revs 553, 645 or 665 was never replaced by a later
  build's table (found 2026-11-17): C#Bash replaces an earlier built-in table it recognizes, unedited, but those three
  were not among the ones it recognized. They are now, so such a file is replaced the next time `help` reads it (one
  line on stderr says so). An edited file is still never touched.
- **932:** a request handed on to WSL said "command not found", 127, when WSL lacked the tool too, though the tool
  was right here: jq's `def` and `foreach` elsewhere said `jq: command not found`,
  and a refusing `.bash/bin` program's request said the same. Now it gets the answer it
  gets with no WSL step: the tool's refusal and why, status 2 (`jq: def (function definitions): not supported by
  C#Bash's in-process jq`), or `<program> does not serve this request, and unix-tools has no other`, 127. Measured
  with a refusing program; a WSL without jq was not tried (the WSL measured had it). `def` and `foreach` themselves are not in
  the in-process jq (KNOWN_LIMITATIONS "Not available").
- **914:** a refused program in `%USERPROFILE%/.bash/bin` was sometimes neither marked nor run again
  (the same refused `git` handed on in one Claude Code call, refused loudly with 128 in the next). Claude
  Code runs a call whose text holds no `<` as `eval '<command>' < /dev/null`, and that `< /dev/null`, like any on a
  group or a builtin, or a closed stdin, reached a program as a pumped empty stream that C#Bash counted as input it
  could not give again. Such a program now gets NUL, as `/dev/null` reaches every program C#Bash starts, so it is
  marked and a refusal is run again.
- **907:** `select` and `coproc` were a syntax error (`coproc CP { echo hi; }`, every `select`, status 2, which stopped
  a script even where the line never ran) or "command not found" (`coproc cat`, 127), and the syntax errors were never
  counted in the request log. Both now parse as bash parses them (`declare -f` prints them back as bash does), and
  running one says it is not currently available, with the link to ask for it, status 2, counted (KNOWN_LIMITATIONS
  "Not available"). `type` calling them keywords was right: they are bash's.
