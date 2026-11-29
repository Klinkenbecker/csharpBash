# Project Context: Bash

> ## RESUME HERE — 2026-11-27 (bash-ec; PUBLISHED hg-1001 = build 999 this day; AFTER IT: hg 1004 user docs stripped of internal information (his rule), hg 1005 + 1006 Wombat's git.exe in the installer and the user docs (his ruling), BUILT NOT PUBLISHED; RULED: the Conservancy question CLOSED by his yes and README's Trademark note (hg 1009); RULED (relayed "1/ yes"): Wombat ships as wombat.exe, git.exe a hard link to it (DECISIONS "Wombat ships as wombat.exe"): TO BUILD when Wombat's next deploy lands (wombat-3a sends its build line); RESOLVED 2026-11-28 (his "yes"): release.sh extended (a changed Wombat build makes a release); PUBLISHING the tip next (hg 1020), which releases Wombat 185. Was GREENLIT (his "got it - publish when build 127 arrives", read as Wombat's NEXT build, after 127, which is already here): when wombat-3a sends that build's line: installer to wombat.exe + git.exe hard link (deploy/wombat.exe the source), pin moved, naming checked, the ~/.bash/bin pair swapped and confirmed, ask wombat-3a/web-36/web-d0 for quiet, compare3, doc review, publish.sh; naming RULED: `git` colloquially, "Wombat" formally; capital "Git" in prose ONLY for PortableGit, ALWAYS with the trademark symbol (DECISIONS "Git in prose only for PortableGit"); DONE hg 1013 (his four answers: Git Bash/Git for Windows count, ®, fewer and every one marked, the Trademark note excepted); RULE: a conflict with the record stops the work for his word (DECISIONS "RULE RESTATED"); was bash-28 in the 11-26 batten-down; BATTENED DOWN through hg 972: seven audit passes). DEPLOYED 999 is current (2026-11-27, bugs list 19 and 20, tr; checked live; web-fe, 13's reporter, not running: tell it when it is); nothing waits to deploy. Bugs list: (9) waits on his sudo for ncal; (10)'s pipe case FIXED in 997 (refused, Permission denied, 1; KNOWN_LIMITATIONS); (19) and (20) tr FIXED in 999; the list holds only (9), his sudo. **GREENLIT (the architect, 2026-11-27, later: "ok, re-start bug fixing, but ask wombat and web to tell you when they are quiet (they both have agents running). When they are both done you can publish?"; it replaces his earlier stop on Wombat's `symbolic-ref` report): the bugs list on Claude's stated positions ((10) a pipe refused "Permission denied" 1; (13) a non-alphanumeric option character never handed on; (9) still needs his sudo for ncal); wombat-3a, web-36 and web-d0 asked to say "quiet"; when wombat AND web are quiet: finish the step in hand (never mid-deploy), commit, then PUBLISH (compare3 on the quiet machine, the doc review, tools/publish.sh with its git as it stands, PortableGit by path: the bare-git switch is still his). DONE: published hg-1001.** Bugs list: (8) done in 979; (9) cal WAITS for a reference (AWAITING); (10) and (14) FIXED in 982 (but (10)'s pipe case: AWAITING); next (11) (compare with GNU first), then the list below in order ([CLAUDE]: (10) with (14)); (13)'s remedy waits on his word.
> **TRUE STATE:** PUBLISHED hg-1001 = build 999 (2026-11-27, DECISIONS "PUBLISHED ... hg-1001"): GitHub main = git 3347a62, releases/latest = hg-1001 (checked); ~/.bash upgraded by it to 999. Before it hg-905 = build 885 (2026-11-22): GitHub main = git 254a441,
> releases/latest = hg-905. DEPLOYED 999 (2026-11-27, bugs list 19 and 20, tr's operands and squeeze; suite 338/0 detached, battery 221 of 237; checked live); before it 997 (2026-11-27, bugs list 13, an option no version has refused in GNU's words, and 10's pipe case refused; suite 337/0 detached, battery 221 of 237; checked live); before it 993 (2026-11-27, bugs list 18, a native program in a here-document loop leaves the rest to the loop; suite 335/0 detached, battery 221 of 237; checked live); before it 992 (2026-11-27, bugs list 16, a large here-document as a file for a program; suite 334/0 detached, battery 221 of 237); before it 990 (2026-11-27, bugs list 12, shopt cannot change login_shell, and 15, cp keeps times only when told; suite 333/0 detached, battery 221 of 237; checked live); before it 986 (2026-11-27, bugs list 11: mv of a folder to another drive removes its source as rm -rf, as GNU; suite 331/0 detached, battery 221 of 237; 985's deploy stopped, 330/1: mv_cross_volume's expected file was not copied in); before it 982 (2026-11-27, bugs list 14 + 10 but its pipe case: /dev/fd/N tests and is written as what the descriptor is; suite 331/0 detached, battery 221 of 237, baseline 216; checked live); before it 979 (2026-11-27, bugs list 8: cp -a keeps hard links within one cp; suite 330/0 detached, battery 221 of 237, baseline 216; checked live; the deploy refreshed ~/.bash's KNOWN_ files, "This copy:" 979); before it 963 (2026-11-25: his "Yes": a Windows path assigned to TMP/TEMP/TMPDIR stored with forward slashes; live, a Claude Code call reads TMP=TEMP=TMPDIR=F:/TEMP; suite 329/0; before it 960: deploy.sh makes staging's sh.exe before its suite and checks the help tables (both worked in this deploy; suite 329/0, battery 221 of 237, baseline 216); before it 957: bugs list 7, the own folder first before every unix-tools step and whatever PATH a script sets (954, 956), with 957's fix of 956's refusal regression (checked live: a Wombat refusal reaches PortableGit); before that 955 (954's fix alone); before it 941, his ONE temp folder rule, bugs list 6; before that 937, bugs list 5, grep's required-literal prefilter; before that 934, bugs list 3, help.json tables of revs 553/645/665; before that 932, bugs list 2b, a hand-over to WSL that WSL lacks too; before that 926, the `>( )` refusal message without its DECISIONS pointer; before that
> 914: bug (1) fixed, an in-process `< /dev/null` / closed stdin reaches a program as NUL; the 910 local diagnostic
> removed) in dist AND ~/.bash/bin (deploy.sh swaps both since 880; DO NOT revert to
> dist-only). Rollbacks: dist keeps all, ~/.bash/bin one. The installer over a deploy-placed ~/.bash: checked 2026-11-22
> (it keeps git.exe, the rollbacks, etc/). Deployed beyond the release: none (999 is published as hg-1001). KNOWN_ files changed between deploys: refresh
> ~/.bash's copies by hand. The reporters' note (907, 932, cmd //c, 937) went to guy-94 on 2026-11-24 (guy-bf ended;
> guy-94 owns ~/.claude here and relays); nothing owed. A peer is told "deployed" only after deploy.sh says DEPLOYED.
> **WOMBAT (git):** ~/.bash/bin/git.exe = Wombat 127 (`-c` allowlist; rollback git.exe.rev102; 2026-11-22). unix-tools (~/.bash/etc/csharpBash.config)
> = `F:/Tools/PortableGit/cmd;PATH;WSL` (HIS line, his "yes" 2026-11-24; Wombat stays first because ~/.bash/bin comes before every step since 957; its refusals go to PortableGit, checked live). Each Wombat
> deploy notice: this session swaps it in by hand (DECISIONS 2026-11-17 "RULED (via Wombat)"; a contract tool for it is
> on the features list). Wombat's session is now **wombat-46** (was git-9d): it has (A2), the wording of the CLAUDE.md git "switch" he agreed (Wombat DECISIONS 2026-11-15, "4/ concur"), which says a loud 128 refusal is rerun, and
> its stale record lines (delivered and confirmed 2026-11-22; it holds its edits for his steer). **RULED 2026-11-27 (his
> "IT SHIPS IN THE INSTALLER, IT GOES IN THE USER DOCS!!!"; supersedes 2026-11-10 step 2): Wombat's git.exe ships in the
> installer now, its repository unpushed, and the user docs describe it.** IN PROGRESS: wombat-3a (Wombat's live session)
> asked for the folder/build to ship, the ~/.bash/etc gitconfig/gitattributes bytes (this machine has gitconfig 25 bytes,
> gitattributes empty, 2026-11-15), and its user-facing known-issues file, whose name beside the install is this session's call. BUILT 2026-11-27 (hg 1006, NOT published): git.exe pinned to Wombat 127 (installer/wombat.build), etc/gitconfig + gitattributes, ~/.bash/wombat/ (KNOWN_ISSUES, KNOWN_LIMITATIONS, docs/USING); AWAITING HIM before any publish carrying it: (a) the Software Freedom Conservancy question on shipping a file named git.exe (Wombat's record; [CLAUDE]: no such release until he answers), (b) Wombat's KNOWN_ISSUES reporting route names internal sessions (Wombat's fix). A Claude session's refused plain git is now handed on (914;
> his "The fix; go" replaced the 2026-11-17 "loud is acceptable"); wombat-46 told the deployed build (963) 2026-11-26 (its switch redraft waits).
> **RULED 2026-11-24 (his "yes"):** his ~/bin/claude.bat is the guy-NN session's (guy-94): C#Bash proposes, it edits
> (the EDITOR line's Ctrl-G check passed 2026-11-24). **RULES (DO NOT re-open):** KNOWN_LIMITATIONS is this session's alone; every report enters KNOWN_ISSUES first. "If you
> see something, say something" (global memory). A "why...?" question is a question, never a go. SUPPORTED TOOLCHAIN
> (RULED 2026-11-15): .NET 10 SDK + Build Tools for VS 2022 (docs/DEVELOPING.md). `BASH_RERUN_ON_127` is public since
> hg-905: renaming it is now a contract change.
> **GREENLIT ("publish; go", 2026-11-22), in order:** (a) DONE, DEPLOYED 907: select/coproc parse and are refused when
> run (the "Not available" refusal, status 2, counted; DECISIONS "BUG FIXED ... build 907", which corrects the reframe's
> "127"). (b) DONE, DEPLOYED 914: bug (1) fixed (DECISIONS "BUG FIXED ... build 914"; cause: Claude Code's `eval '...'
> < /dev/null`, on record since 2026-10-03). Next: the rest of the bugs list in order (bug-fixes-dont-wait).
> **BUGS LIST (KNOWN_ISSUES "Open"), in order:** (2b) FIXED 2026-11-24 in 932 (a hand-over to WSL that WSL lacks too
> gets the no-WSL answer, not "command not found"; the refusal-protocol hand-over had the same flaw, fixed with it;
> red on 926 / green, case fallback_chain; the builtin path's exact case, a WSL without jq, not run here; DECISIONS
> "FIXED ... 932"); (3) FIXED 2026-11-24 in 934 (help.json tables of revs 553, 645, 665 now recognized and replaced;
> red on 932 / green, case help_refresh; this machine's ~/.bash/help.json was 553's); (4) MOVED 2026-11-24 to KNOWN_LIMITATIONS
> (`cmd //c` and a quoted argument: Git Bash 4.4 and 5.3 give the same output byte for byte; cmd reads its line raw;
> not special-cased, the platform's behavior; a cmd special case would be a feature, his to ask for); (5) FIXED
> 2026-11-24 in 937 (grep skips a line without a literal every match must hold, GNU's way; 1.5 s -> 0.08 s on a
> 3 MB file, GNU 0.08 s; case grep_required_literal_gnu, a mutation fails it; lines that hold the literal are still
> backtracked: .NET NonBacktracking a possible follow-up, not built); (6) FIXED 2026-11-24 in 940 by HIS RULE, ONE temp
> folder (DO NOT re-open: "one and only one view of where TEMP and TMP are ... _THE SAME PLACE_"; "Yes, fix all three"):
> TMP, TEMP, TMPDIR set to /tmp's folder at start; a C#Bash child inherits it whatever was typed; mktemp reads the
> shell's TMPDIR; case temp_one_place, red on 937; (7) FIXED 2026-11-24 in 954 + 956 + 957 (the reorder gap; 957: a refusal was no longer rerun in the installed layout, caught by the deploy gate; every variation in case unix_tools_order, his "every variation") FROM THE RECORD (USING step 3; RULED 11-11, 11-15; his "fallback _only_"): this shell's own folder before every unix-tools step (DO NOT re-open; DECISIONS "FIXED (bugs list 7, from the record)"; case own_dir_before_unix_tools, aot-only, red on 941): was whether a unix-tools folder named before PATH
> outranks this shell's own bash/sh; (8) FIXED 2026-11-27, DEPLOYED 979 (`cp -a` keeps hard links within one cp, as GNU; -a, -d, --preserve, --no-preserve in order given; case cp_hardlinks_gnu, red on 963; DECISIONS "FIXED (bugs list 8"; mv across volumes not changed, GNU unmeasured); (9) `cal` reads only `cal MONTH
> YEAR`: `cal 2025`, `cal -y 2025`, `cal --bogus` print this month, status 0 (found 2026-11-24); (10) FIXED 2026-11-27 in 982, ITS PIPE CASE in 997 (his go on Claude's position: refused, Permission denied, 1; KNOWN_LIMITATIONS; case dev_stdin_pipe_refused, authored): `> /dev/stdin`
> "No such file or directory" whatever stdin is (guy-94, 2026-11-24, 941; measured: Git Bash/GNU reopen what fd 0 is
> for writing: null 0, a file emptied and written, a pipe Git Bash "Permission denied" 1 / GNU writes; the fix needs
> fd 0's kind and path in both the in-process redirect code and the child launch, Evaluator.cs ~3223 and ~2705);
> (11) FIXED 2026-11-27 in 985 (compared with GNU: copy all, remove what it can, a write-protected file too, name each entry kept, rc 1; RmTree with the tool name "mv"; case mv_cross_volume's folder form, red on 982, aot-only so the deploy's suite is its green; checked by hand on the JIT build holding a running AOT copy). Was: a cross-volume `mv` whose source cannot be removed copies everything, removes
> what it can, and says only "cannot move 'SRC' to 'DST': Permission denied" (1), not that a copy was left (found
> 2026-11-24 when his mv of a Program Files folder left a 50 MB copy in this repo; removed; Claude recalls GNU saying
> "cannot remove 'file'"; the first WSL run was INVALID: C#Bash converted its /tmp argument to F:/TEMP for wsl.exe, a relative path in Linux, so it moved within one file system and left an F: folder in this repo, removed; rerun with MSYS_NO_PATHCONV=1: probe F:/TEMP/bash28/mvx.sh; GNU's single-FILE answer is already in tests/expected/mv_cross_volume.out, `mv: cannot remove 'SRC': Permission denied`, rc 1: only the folder form is unverified; held back from KNOWN_ISSUES until compared); (12) FIXED 2026-11-27 in 989 (shopt -s/-u login_shell and -O login_shell ignored, status 0, as GNU; startup marks -l by MarkLoginShell; case shopt_login_shell_gnu, red on 986): `shopt -s login_shell` changes the option (web-d0, 2026-11-25; GNU ignores it, status 0; Claude Code's snapshot sets it, so every call reports a login shell); (13) FIXED 2026-11-27 in 996 (his go on Claude's position: a short option that is no letter or digit is refused in GNU's words and status, tool by tool, never handed on; unzip exempt; env and dd's own parsers too; case invalid_option_refused_gnu, red on 993): an option no version of the tool has (grep -F "- x": the space) is handed on instead of refused with C#Bash's own GNU-worded error (web-fe, 2026-11-25; [CLAUDE] proposed, not ruled: a non-alphanumeric option character is never handed on); (14) FIXED 2026-11-27 in 982 with (10) (DECISIONS "FIXED (bugs list 14"; case dev_fd_kind_gnu): `[ -p /dev/stdin ]` false on a pipe (wombat-3a, 2026-11-27, 963; measured: GNU 5.1 true for /dev/stdin, /dev/fd/0, /proc/self/fd/0, `[[ ]]`, a `bash -c` child; `[ -p <(true) ]` false is BY DESIGN (DECISIONS 2026-09-04 decision 6, `<( )` a temp file; now in KNOWN_LIMITATIONS); NOT a regression or a re-report: FileTests.cs returns false for `-p` on every path since rev 39 (2026-09-04) and for devices since rev 175 (2026-10-10, /dev/std* defined only for the console and /dev/null), recorded nowhere before; Git Bash 4.4 false but /proc/self/fd/0; also `[ -f /dev/stdin ] < file` false, GNU true; probe F:/TEMP/bash28/pprobe.sh; [CLAUDE] the same missing fact as (10), fd 0's kind, in-process and at a child's start: fix them together); (15) FIXED 2026-11-27 in 990 (the times decided in cp's ordered option pass with the links; case cp_preserve_times_gnu, red on 986): `cp --preserve=LIST` keeps the modification time whatever the list (found 2026-11-27 fixing (8); GNU keeps it only for a bare --preserve, -p, -a, timestamps, all; measured); (16) FIXED 2026-11-27 in 992 (HereFd at child launch: a delete-on-close temp file over 65,536 UTF-8 bytes; case heredoc_child_file_gnu, red on 990): a program given a here-document or here-string over 65,536 bytes gets a pipe, GNU 5.1 a temp file (found 2026-11-27 fixing (14); InPumpFd at child launch); (21) sed's `e` command not built in (a reporter, 2026-11-27, 999: handed on to an old UnixUtils sed on this machine, which lacked -i and got `/b/e ...` converted as a drive-B path, as PortableGit's bash converts it too: platform; [CLAUDE]: build `e`, `e command` and `s///e` in-process, a feature on the features list, not a refusal, which would contradict the 2026-09-04 hand-on rule for commands GNU has); (19) FIXED 2026-11-27 in 999 with (20) (tr: stopAtFirstOperand, GNU's operand rules and words; (20) -s with two sets squeezes the last set's characters after translating, `tr -s a b` of aab gave bb; case tr_operands_gnu, red on 997): `tr` reads an option after its first operand (found 2026-11-27 fixing (13): `tr a "- x" f`; GNU: every word after the first operand is an operand, "extra operand"); (18) FIXED 2026-11-27 in 993 (wombat-3a, 990: a native program in `while read; do prog; done << EOF` took the whole rest of the document, the loop ran once, silently; HereDocReader becomes a C#Bash pipe at the first child and CurrentStdin feeds it with the give-back; case heredoc_loop_child_gnu, red on 992; DECISIONS "FIXED (bugs list 18"); (17) WITHDRAWN 2026-11-27, NOT a code bug; its doc change DONE (DECISIONS "DONE (his request, relayed by guy-8b): USING's lookup text") (guy-8b's correction, the architect's words relayed: "c#Bash does not use the system PATH to 'first find' _any_ unix tool, it only uses its own .bash/bin dir for that. The fall-back PATH specified for unit-tools however _is_ the system PATH"; the code has done that since 954; what remains is USING's overloaded "PATH", his cost request and WSL always last: a doc change). As first logged: a unix-tools folder named before PATH wins the FIRST lookup over PATH (guy-8b for the architect, 2026-11-27, measured on 806, still so in 982; HIS RULING relayed: "the fall-back list is completely independent of the PATH c#bash uses for the 'first find'", "the USING doc is wrong"; it matches his 2026-11-24 "Nothing in _any_ those locations should be primary", which 954 under-implemented, and replaces the 2026-11-11 ruled order "in-process; the configured folder; PATH; WSL"; the published contract changes, so its details are AWAITING; his doc request rides with it).
> FEATURES: THE REQUESTS NOW LIVE IN KNOWN_ISSUES "Requested, not built yet" (his "yes", 2026-11-28: sed e, BASH_EXECUTION_STRING, jq def/foreach, jq todate, coproc; user-facing, no names, with counts); internal-only here: a contract tool for the Wombat swap (both names, wombat.exe and git.exe, moved together). History: a separate git for Claude Code itself: BUILT 2026-11-24 in installer/claude.cmd (BASH_CLAUDE_GIT = path default / none / a git; case claude_cmd_git); INSTALLED here 2026-11-24 (claude.cmd + his claude.bat none; DECISIONS "INSTALLED on guy-windows8"); CHECKED 2026-11-24: his "setup still works correctly" (relayed by guy-94; Ctrl-G checked later, see DONE below), and guy-94 landed the CLAUDE.md wording (~/.claude 7ee1720), so DONE (claude.cmd.prev kept as the fallback); MCP plan when MCP comes: git folder first then the full PATH, a stand-in git for none (Claude, not ruled); DECISIONS "FEATURE REQUESTED ... separate git"); `coproc` (claude-c3); jq `foreach` and `def` in-process (see A3); a contract tool for the Wombat swap; jq `todate` in-process (wombat-46, 2026-11-26: ~/.claude/sessions start times are epoch ms, wanted as ISO times; falls to WSL's jq today);
> `BASH_EXECUTION_STRING` (found 2026-11-22, unset in C#Bash; SECOND request 2026-11-25, web-d0: to read back the exact -c text, e.g. how Claude Code wraps a call). RULED 2026-11-22: no CLAUDE_CODE_DISABLE_GIT_INSTRUCTIONS
> anywhere ("We don't need it after all"; includeGitInstructions false in settings.json does it).
> **AWAITING THE ARCHITECT (do NOT decide):** (9) cal's reference (2026-11-27: WSL's Ubuntu 22.04.5 has no cal; its `cal` is the ncal package, BSD's, candidate 12.1.7+nmu3ubuntu2, `sudo apt install ncal` needs his password; util-linux's cal, which KNOWN_ISSUES (9) names, is not packaged for 22.04; [CLAUDE]: ncal in WSL, the project's reference environment; falsifier: C#Bash's month layout was modeled on util-linux's and ncal's differs, then his pick; (9) waits, the list goes on); the publish is GREENLIT (above: when wombat and web are quiet); Wombat as publish.sh's and release.sh's git (his "why are you not using wombat for git?", 2026-11-27: both scripts set GIT=F:/Tools/PortableGit/bin/git.exe = git 2.56.0.windows.4, measured 2026-11-27; publish.sh:31's "git 2.28 here" and the github-push-token memory are stale; CLAUDE.md:92 now says, his 2026-11-27 *"ok, make the switch now."*: bare `git` where `git --version` says wombat, refusals handed on to PortableGit; [CLAUDE]: both scripts to bare `git` (only a bare name is handed on; by path is never rerun), which reverses the 2026-10-19 "configured, never searched for": HIS call; else by path to ~/.bash/bin/git.exe after a Wombat check of every command publish uses, the HTTPS push with `-c http...extraHeader` the doubtful one); Windows Sandbox for the clean-machine toolchain proof (his elevated dism +
> a restart); README.md:55-56's mention of users' own PowerShell, keep or remove (Claude: keep, it only says where the
> PATH takes effect; the setx instruction line went at hg 856 on his go); a nightly publish (his: "I will ponder";
> nothing scheduled); (A2) the CLAUDE.md git "switch"
> wording predates the protocol (only a marked 127 is rerun): wombat-46 redrafts it, then his word; (A3) whether guy-0a's
> report is the second request of "RULED: jq `def` deferred until a second request" (Claude: yes, two sessions; a fork
> for his review, NOT covered by a bare go).
> (A4, closed 2026-11-22, is history: DECISIONS "RULED (via Wombat's session): A4 closed".)
> **Optional, his:** TMP and TEMP in his own claude.bat for a Claude-only temp folder (USING shows how; not needed for spelling since 963).
> **GROUNDING NOTE:** Claude Code's `eval '...' < /dev/null` wrap is on record since DECISIONS 2026-10-03 ("the first
> external in any command containing `<`"); the contract memory's 10-16 "no longer" was wrong. Search DECISIONS before
> trusting a memory about stdin, `<` or NUL (DECISIONS 2026-11-22 "CORRECTION (grounding)").
> **DONE (2026-11-24):** the JIT build makes sh.exe since hg 959 (measured: it runs beside Bash.dll; before it, the JIT suite's sh was the INSTALLED build); deploy.sh makes staging's sh.exe before its suite and checks every earlier help table's hash (his "yes", hg 960). This machine's unix-tools is HIS line F:/Tools/PortableGit/cmd;PATH;WSL (his "yes", checked live). Ctrl-G CLOSED (his prompt; the edit comes back).
> **PUBLISHED hg-1001 (2026-11-27), DONE:** compare3 on 999 (quiet: wombat-3a, web-36, web-d0 said so), the doc review (hg 1001), publish.sh (console suite 338/0), releases/latest checked; wombat-3a, web-d0 and guy-8b told. OWED: guy-8b's answer to the jq `def` check on guy-windows11 (asked: a WSL without jq gives the refusal, status 2; that WSL has no jq, confirmed by guy-8b; the install waits on HIS word, guy-8b put it to him; answered guy-8b: with BASH_CLAUDE_GIT unset the new claude.cmd gives Claude Code the first git.exe's folder on PATH, where 806's gave ~/.bash/bin; BASH_CLAUDE_GIT=none in that claude.bat keeps today's, Claude's suggestion; never install from a session started through claude.cmd, the 927 fragment hazard); after guy-windows11 has C#Bash and Wombat's git.exe: tell wombat-46. OPEN [CLAUDE]: the 999 run against 885: loop +7 %, func +4 %, coreutils +9 % (the launch baseline read +22.4 % before the rows): measure AOT against AOT (rollback dist/Bash.exe.rev885 is kept) before calling it a regression or noise.
> **NEXT PUBLISH (the same way):** `grep -r "REMOVE BEFORE ANY PUBLISH" Bash` empty; compare3 hosted by C#Bash (`dist/Bash.exe tests/bench/compare3.sh`, a quiet machine: ListAgents);
> the doc review (README table + startup line; PERFORMANCE's measured-on paragraph, wins and pipeline lines, the caveat
> line naming the table's rev; case counts in README and docs/DEVELOPING.md; `tools/perf-history.sh --add`); KNOWN_ISSUES'
> fixed-since section becomes the release section (the older release's section dropped); `tools/publish.sh <msgfile> C:/Users/guy/klinkenbecker.gh-token`.

> ## (older block, superseded) RESUME HERE — 2026-11-12 (bash-1b). DEPLOYED 798 (785: the fallback chain, daq-a1's two fixes, facts-8a's PIPESTATUS, the cygpath hint; 787: git-9d's nullglob leak; 789: facts-8a's mv fix; 798: help fallback + the no-topic hint; reporters told). PUBLISHED 2026-11-14: hg-801 with build 798 (DECISIONS "PUBLISHED: hg rev 801"); ~/.bash runs 798. PUBLISHED 806 as hg-811 (2026-11-14): PIPESTATUS written only when read + the awk parameter pass-through fix + the advantage graph; ~/.bash runs 806. DEPLOYED 816 (access-time = default|preserve, benchtimer limit; not published). GREENLIT 2026-11-14 ("1/ yes 2/ yes"): (1) POWERSHELL REMOVED (hg 826, DECISIONS "DONE ... PowerShell removed"; the bash runners proven equivalent first; DEPLOYED 827 through them: suite 307/0, battery 220; open: README's two user-PowerShell lines); (2) ZIG SPIKE DONE (DECISIONS "SPIKE"): zig links and makes the import libs, not MSVC's CRT; AWAITING HIM: VS Build Tools or a permitted exception (plan in DECISIONS 2026-11-14 "DEPLOYED 816"). AT EACH PUBLISH (ruled 2026-11-14): `tools/perf-history.sh --add` in the doc review (publish.sh refuses without it). Bugs list empty. The benchmark is PUBLISH's, never deploy's.
> **NEXT (GREENLIT, the features list in order): (1) find -anewer/-cnewer DEPLOYED 768 (no
> benchmark: it cannot slow it; the architect, 2026-11-11, "why do I want a window for 766?"). (2) the jq batch DEPLOYED 770 (with the contains bug fix). (3) the fallback chain BUILT 778 (DECISIONS "FEATURE BUILT (features list 3)"; %USERPROFILE%/.bash/etc/csharpBash.config, `unix-tools = folder;PATH;WSL`, default PATH;WSL; installer writes none: InstallGen cannot keep a user file)
> Features list now EMPTY. Bugs first whenever one is reported. UNCONFIRMED reading: "make sure the specified
> fallbacks are published" = the fallback chain stated in the
> published docs: DONE (USING.md "The fallback chain"). Stated, not yet ruled: SetFileTime holding the access time
> (Windows moves it on any handle open; Git Bash does too).**
> **TRUE STATE: DEPLOYED 827** (`1.0.0+hg.677486cf396e 827`, rollback dist/*.rev816). **PUBLISHED (2026-11-14): GitHub main = git 8583518 = hg 811; release hg-811 = build 806. Before that: hg-801 = build 798; GitHub main = git
> 273943b = hg 756; release hg-756 = csharpBash-setup.exe with build 754** (this machine's ~/.bash runs 754; new
> sessions start on it). PUBLISHED 2026-11-11: 729-754 (DECISIONS "PUBLISHED: ... hg rev 756"; KNOWN_ISSUES lists
> each). Deployed beyond the release: 765-798. The next publish needs his word, a benchmark window (12 sessions asked)
> and the doc review (KNOWN_ISSUES's release section). WAITING (RULED 2026-11-10): after Wombat's Plan 4 (git-b3 says when), the installer adds
> Wombat's git.exe to ~/.bash/bin from its deploy folder (path to change), with ~/.bash/etc/gitconfig (symlinks = false) and an
> empty ~/.bash/etc/gitattributes (DECISIONS 2026-11-11; git-b3 sends the bytes). A direct run of a case: `< /dev/null`. 726 = no Git search at start-up (716), awk rand()/srand() on System.Random (725), the tests'
> MSYS pinned to PortableGit-2.28.0/usr/bin (else a PATH search for msys-2.0.dll, else BYPASSED, loud, never a
> failure). compare3: baselines (sieve + HOSTNAME.EXE launch), Git Bash and WSL optional, any Git Bash version shown
> under its title. Startup moved from ~9 to ~10.7 ms on 2026-11-06/07 for EVERY build and for Git Bash: the machine,
> not C#Bash (old builds measured alike; cause unmeasured, memory pressure suspected). DECISIONS 2026-11-09 has each.
> RULED 2026-11-09 (every project): NO TOOL'S SOURCE, ever, nor recall of it ("we don't translate any tools source").
> RULED: contracts and current-state docs state only what is (history is in the file history).
> **THE PROCESS (RULED 2026-11-11, the architect): TWO LISTS, BUGS and FEATURES, the same process for both (verify
> against GNU, test red-then-green, suite both modes, deploy, one message to the reporter); BUGS FIRST; features
> ordered by LEAST HIT ON PERFORMANCE first (the architect, 2026-11-11: "order speed by 'least hit on performance'");
> a feature that would SLOW THE BENCHMARK needs a separate consult first. A bug is verified, its position stated, and its fix started in the same turn (no "10 minutes": there
> is no clock between turns).**
> **BUGS:** none on the list (fixed 765-789: KNOWN_ISSUES "Fixed after this release"). AWAITING HIM: KNOWN_ISSUES "Open" holds two
> bugs not on the list (`@( )` in `[[ ]]`; arithmetic error wording) while the file now means "being worked on"; Claude's
> position: put both on the list, `@( )` first. KNOWN_LIMITATIONS.md (new, 2026-11-12): limitations / by design / not available.
> **FEATURES (approved, least hit on performance first):** (1) find -anewer/-cnewer: DEPLOYED 768 (jq --rawfile was in since 2026-11-07; small additions inside
> code that runs only when asked); (2) the jq batch DEPLOYED 770 (paths, leaf_paths, path(), getpath, delpaths, tostream, walk,
> recurse(f), limit, indices, index, rindex, splits, inside, label/break, input_filename, -S; the architect: "add them"; nothing unless
> used, but the binary grows); (3) WSL as the default fallback for external Linux tools, overridable or "none" (ruled
> 2026-11-09; how the override is set is HIS: bring a proposal; a check on every command not found, ~0.14 s per WSL
> start when used); its fallback chain stated in the published docs. A feature that WOULD slow the benchmark
> (code on its path) is a consult first (his rule); one that cannot goes through the normal process, no window. NEEDS counted, not approved: column, extglob. TBD list (e): build and deploy dependencies.
> (History, done: the calibration's go and window.) Do NOT run compare3 without his go and a window.
> - What happened: the 704 publish's compare3 (2026-11-07 16:48) was STOPPED before it appended to results.md (checked:
>   no 704 table, results.md unchanged, no benchtimer left): F:/Tools/PortableGit had become bash 5.3.15 (installed
>   2026-11-07 10:33, guy-bf deleted the old 2.28), which adopts the PWD its parent hands it (C#Bash's `F:/x`), so `pwd`
>   gave F:/... and to_wsl made /mntF:/... (every WSL row FAILED), and Git Bash's column got much faster. The architect:
>   "The bechmark should not have changed at all. If the benchmark fails, then the tests should have failed too, before
>   ever reaching the benchmark." Explained to him: no test runs Git Bash's bash.exe; the benchmark is its only user.
>   He also: "we are writing our own git [Wombat]. when that is finished i am disposing of PortableGit and git bash will
>   be no more."
> - Done (hg 708, DECISIONS "PREPARED"): PortableGit 2.28.0 64-bit downloaded (SHA-256 0cd68218...3b13 = published) and
>   unpacked (WSL's 7z) into F:/Tools/PortableGit-2.28.0 (bash 4.4.23(1)-release, the reference build; 301 MB; on no
>   PATH; post-install.bat NOT run). compare3.sh: GITBASH pinned there, refused unless 4.4.23(1)-release; `here` by
>   `pwd -P`; to_wsl takes F:/x and /f/x; a WSL-sees-the-folder check before timing; the host is no longer refused and is
>   printed ("host :"). Dry-checked under both hosts. NOT yet timed.
> - On his go: A = `F:/Tools/PortableGit-2.28.0/bin/bash.exe tests/bench/compare3.sh` (host Git Bash, the reference);
>   B = `dist/Bash.exe tests/bench/compare3.sh` (host C#Bash 704); A again. Each from F:/Koliada/Tools/bash, output to a
>   file of Claude's own (memory task-output-can-vanish), a quiet machine (ListAgents: none busy). A-to-A = noise,
>   A-to-B beyond it = the host's effect: report the per-row deltas, record them (DECISIONS, PERFORMANCE).
> - Then THE PUBLISH (his earlier go): the doc review from a host-A run (README table + startup line "It starts fast",
>   docs/PERFORMANCE.md's measured-on line and figures; counts 278), KNOWN_ISSUES.md is ALREADY the 704 release's (Fixed
>   in this release (build 704) since hg-686; no-cygpath and extglob Limits lines), commit, then
>   `bash tools/publish.sh <msgfile> C:/Users/guy/klinkenbecker.gh-token` (msgfile first line "C#Bash at hg rev <tip>: ...",
>   body: 690-704 summary, see DECISIONS 2026-11-07/08). publish.sh: console suite, push, release hg-<tip> (installer only),
>   download-back, this machine's ~/.bash upgraded and checked (stamp, SHA-256, sh.exe, claude.cmd, KNOWN_ISSUES.md).
>   Check GitHub's releases/latest afterwards (it lagged after hg-686). Tell guy-bf? No: nothing owed.
> **AFTER THE PUBLISH, in order:** (1) koliada-net-b9's BUG (704): `x=$(( ((2026 - 2000) & 63) << 26 ))` fails "Unexpected
> character ')'" (inside a function "unexpected end of file"); GNU 1744830464; controls `$(( (26 & 63) << 26 ))` fine:
> verify, raise with a position, wait 10 min, fix, ONE message to koliada-net-b9. (2) GO (the architect: "Yes, that; go"):
> NO cygpath built-in ("get over it, you don't need cygpath"): a hint in the not-found message for `cygpath` alone
> ("C#Bash's paths are already Windows-rooted: use \"$PWD/x\""), verify `realpath` gives C:/ (then add it to the
> KNOWN_ISSUES line), tell lantern-5f (its memory says use cygpath -w) the equivalent. Deploy both together.
> **TRUE STATE:** **DEPLOYED rev 704** (`1.0.0+hg.63492c1217e6 704`; dist/sh.exe a HARD LINK to dist/Bash.exe; rollback
> dist/*.rev702). **PUBLISHED: GitHub main = git 14a6f22 = hg 686; release hg-686 = csharpBash-setup.exe (build 681) ONLY**
> (Bash.exe dropped from releases, RULED 2026-11-07). Deployed, NOT published: 690 (POSIX classes as GNU in UTF-8), 692
> (quoted characters plain in brace/glob expansion), 694 (rm and device names: guy-bf's, told), 696 (=~ escapes literal),
> 702 (array assignments beside others: git-b3's, told), 704 (a device name with a folder part is the file, a bare one
> the device: RULED). docs/unserviced-log.md: the request log's spec, AGREED with git-b3/Wombat (delegated by the
> architect; secrets as *** in args/message). guy-e3's review: all done. REFERENCES (the architect, 2026-11-07 = the 2026-10-12 RULING): GNU bash is the gold master; Git Bash decides
> what Claude relies on on Windows (what a Windows program receives). Suite: 278 cases (4 AOT-only); battery 237 probes,
> 217 pass. Untracked root files BENCHMARK-PROVENANCE.md
> and "The Windows Shell Tax.url" are the architect's: leave them. His install on this machine (C:/Users/guy/.bash/bin,
> PATH declined) is upgraded by release.sh at every publish.
> **SINCE 2026-11-07 (the architect's decision, done by guy-bc): NEW sessions on guy-windows8 start on ~/.bash/bin/Bash.exe
> (the PUBLISHED build: 681 since hg-686)** via C:/Users/guy/bin/claude.bat -> ~/.bash/bin/claude.cmd (old file: claude.bat.dist677).
> dist/ stays on the system PATH (entry 3), AFTER ~/.bash/bin: inside such a session `bash` by name is ~/.bash/bin's
> (measured 2026-11-08 by bash-1b: `type -a bash` = ~/.bash/bin/Bash.exe, then dist; $BASH = ~/.bash/bin, 681). The
> status line runs `bash` by name since 2026-11-07 (~/.claude settings.json, commit 285c529, guy-bc = the home-folder
> session, restarted the same day as guy-bf, so it no longer remembers the work: the commits are the record): ~/.bash/bin's in a new session, whose claude.exe PATH is that folder alone. So a DEPLOY reaches only sessions
> started before that change; a new session gets a fix only from a PUBLISH (or `dist/Bash.exe` by path). Running
> sessions keep the shell they started with (bash-1b: ~/.bash/bin, 681). The record: ~/.claude commit b60267f (CLAUDE.md's start bullet).
> guy-windows11 (guy-e3, relayed by guy-bf, 2026-11-07): hg-686 installed (681, KNOWN_ISSUES.md 681), the same
> ~/bin/claude.bat hand-off, user PATH starting with %USERPROFILE%/bin. Both machines now run the published 681.
> **DONE 2026-11-05 (DECISIONS has each):** unzip in-process (645); the stdin give-back (642); the timeout interrupt (646);
> no debug symbols (643, 644: publish-aot.cmd fails on a .pdb); the CRLF rule (648-655, "RULED" + "CORRECTED": the line
> tools parse CRLF as a line end; a line passed through or edited in place KEEPS its CRLF; what a tool MAKES from it
> ends in LF; pipes and files stay bytes; the global CLAUDE.md limit removed).
> **AWAITING THE ARCHITECT (do NOT build before his word; Claude's positions in DECISIONS):** `file` for text files
> (daq-a1, 2026-11-06). RULED 2026-11-07: jq `def` DEFERRED until a second request (do NOT build). STILL OPEN, Claude's
> list (KNOWN_ISSUES.md "Open"): `@( )` in `[[ ]]` with extglob off; the arithmetic error wording. Found, not chased:
> awk's strtonum (gawk) refused; C#Bash's request-log lines redact no secrets yet (docs/unserviced-log.md: a candidate);
> a one-off MSYS echo.exe empty output in a Git-on-PATH suite run (passed 15 reruns; a busy machine). OPEN questions put
> to him: diff and the CRLF rule (Claude: leave diff byte-exact); whether "It is a bug" reaches beyond the line tools;
> INST-Q-055 (installer-a4's, to him). SETTLED 2026-11-07: Git Bash's `--file=/c/x` (built 677); device names (704).
> **CLAUDE'S CALL (delegated 2026-11-07, DECISIONS "DELEGATED"):** the test runners leave PowerShell: bash scripts run by
> the DEPLOYED dist/Bash.exe, testing the candidate build; detached launches through tools/benchtimer; wall time
> measured before and after.
> **PENDING REPLIES (no action owed):** c-parser-ac's `\x27` repro (that session has ended; c-parser-92 is live).
> **LIVE SESSIONS (2026-11-08, 12; bash-1b is C#Bash):** daq-a1, lantern-92 (was lantern-5f), c-parser-92, msp430-be, installer-a4, koliada-net-forms-cb,
> nupkg-33, kes-install-43 (real hardware installs), qa-de, koliada-net-b9, guy-bf (home folder; was guy-bc before a
> restart), git-b3 (Wombat, F:/Koliada/Tools/wombat since 2026-11-15, was .../git: a git.exe for ~/.bash/bin, one installer artifact later).
> esdk-a2's CC8051 build runs ON dist/sh.exe + dist/Bash.exe when it is live. Message only the session that must act or
> know (memory peer-messages-flood-his-screens).
> **HOW WE WORK:** a peer's BUG: verify against GNU, raise with a position, wait ~10 min, fix (a GNU-checked case red on
> the deployed build, mutations, the suite in both modes AND once with Git's cmd on PATH, commit), deploy (NO window,
> no go-round: the swap is two renames, RULED 2026-11-01; only compare3 needs quiet), ONE message to the reporter,
> record. A FEATURE or DESIGN change waits for the architect's word. Publish only on his word (compare3 in a quiet
> window + the doc review + tools/publish.sh). RULED 2026-11-01: deploy.sh runs the suite -Detached only; publish.sh
> runs it with a console on dist/Bash.exe first; deploy makes dist/sh.exe a HARD LINK to dist/Bash.exe (confirmed with
> -ef, else a copy). The runner compares STDOUT only: a case shows its stderr with `2>&1` itself. NEVER sweep the shared
> TEMP (other sessions' live files). American spelling everywhere (global rule; history verbatim). Every byte matters.
> **THE OPEN LIST (RULED 2026-11-05, "So that's 9 issues, with nothing being done about them…": when no peer bug
> presses, build these in order on Claude's stated positions; memory work-the-list-when-idle. NOT Claude's alone:
> another session's item, his machine, publishing, a new design fork with no stated position):**
> (a) small gaps: awk rand()/srand() AWAITING THE ARCHITECT (never from gawk's source: RULED 2026-11-09; Claude's
>     position in DECISIONS "no tool's source"); jq --rawfile; find -anewer/-cnewer/-newerXY (they fall to a PATH find).
> (b) the runners (CLAUDE'S CALL above).
> (c) found, not chased: a nested C#Bash `read` takes a whole pipe (GNU reads a pipe a byte at a time); feeding a native
>     child is slow (1M lines ~250-375 ms vs Git Bash's 73).
> (d) older (DECISIONS, the history blocks below): the awk suite HANG (rev 360); arithmetic-error parity; R4 items 4-9 +
>     OutputEncoding; output buffering's design; a polite web fetcher; deploy.sh's EarlierHelpTables guard; PortableBash
>     / 2.0 (its own session); parked: serial I/O, `compgen -c`. WATCH: external_redirects failed once (check commit first).
> (e) TBD, the build's and deploy's outside dependencies (the architect, 2026-11-09: C#Bash must build and deploy
>     "with _NO_ external dependancies"; ".NET is never 'external', however the 'never event horizon' is never that far
>     away!"; WSL PERMITTED as .NET is, 2026-11-14: "WSL is another permited exception to TBD"): the AOT link needs Visual
>     Studio's C++ tools (publish-aot.cmd, vcvars64.bat); the runners are PowerShell (run-tests.ps1, run-compat.ps1);
>     publish.sh needs git.exe to push. MSYS and any extra Unix tools are users' luxuries, never required.
> **SETTLED 2026-10-31..11-07, do NOT re-open (DECISIONS has each):** the CRLF rule and its correction (above); $PATH's two forms (`/c/x:/f/y` inside,
> `C:/x;F:/y` forward slashes at every exit; empty entries kept; `./A`; colon-list arguments as Git Bash); dd and cksum
> in-process (GNU 8.32); awk any RS (gawk 5.1) and RT; kill/kill -0 and `wait $!` as GNU; `<( )` forward-slash path
> (findstr and cmd's type cannot open forward-slash folder paths: accepted, as for $PWD); `$!` stays synthetic;
> grep -P `\Q...\E`; grep -f with an empty file; help's path forward slashes; the installer's PATH default "no".
> (Unblocked 2026-11-03: 626 deployed once Brave was quit. The page file is now 8192-65536 MB, in effect after a restart.)
> **NEXT:** peer bugs first (the bug-fix rule); then the open list in order, (a) to (d). Publish only on his word.
>
> ## RESUME HERE — 2026-10-31 — HISTORY: superseded by the 2026-11-07 block above
> **TRUE STATE (verified 2026-10-31, written at hg 569):** **DEPLOYED rev 568** (`1.0.0+hg.67b82a75e52b 568`: dist/Bash.exe
> AND dist/sh.exe; suite 235/0 both modes, battery 217; rollback dist/Bash.exe.rev564 + dist/sh.exe.rev564).
> **PUBLISHED 2026-10-31: GitHub main = git 5abfc5f = hg rev 555; latest release hg-555 (Bash.exe build 553).**
> Deployed, NOT published: 557 (kill/kill -0 on a finished job's $!; kill $! from a subshell), 558 (`wait $!` for an
> ended job), 563 (awk RS other than newline, RT), 567 (`<( )` forward-slash path; procsub case in its own TEMP).
> Suite: 243 registered cases (3 AOT-only; README and docs/DEVELOPING say 239: the next publish updates them).
> Untracked root files BENCHMARK-PROVENANCE.md and "The Windows Shell Tax.url" are the architect's: leave them.
> **LIVE SESSIONS (ask ALL for each deploy slot, and a quiet ~25-min window for compare3 before a publish):**
> koliada-net-73, installer-a4, kes-term-a1, koliada-net-forms-cb, qa-de, c-parser-ac, kes-install-43, esdk-a2 (it runs
> the ESDK CC8051 build ON dist/sh.exe + dist/Bash.exe: tell it "swap done" first; it holds builds while asked).
> **HOW WE WORK NOW (memory bug-fix-rule):** a peer's BUG report: verify against GNU, raise with a position, wait ~10
> min, then fix (GNU-checked case red on the deployed build, mutation checks, suite both modes, commit), slot, deploy,
> notify, record. A FEATURE or DESIGN change waits for the architect's word. This SUPERSEDES the older "RULES: deploy
> only on 'deploy and notify'" line below for bug fixes and greenlit work (each still asks every session for the slot).
> Publish only on his word: compare3 on the
> deployed build in a quiet window + doc review (README table/startup line/case count, docs/DEVELOPING count,
> docs/PERFORMANCE figures) + tools/publish.sh (token C:/Users/guy/klinkenbecker.gh-token, never printed).
> **AWAITING THE ARCHITECT (do NOT build before his word):**
> 1. (DONE 2026-10-31: dd/cksum built 553, deployed, PUBLISHED hg 555 with $PATH's two forms and the grep fixes.)
> 2. (DONE: kill/kill -0 (557, installer-a4) + `wait $!` (558) as GNU, DEPLOYED 559; not published: his word.)
> 2b. **AWAITING THE ARCHITECT: the installer, phases 3-5 UNBLOCKED** — Installer INST-Q-046 BUILT (Installer rev 33,
>    INST-037, ratified: InstallGen 0.0.3 + specification 2 replace a file in use: set aside, report "the running copy
>    was set aside"; a file held without share-delete: exit 8, nothing installed; declare `"schema": 2` to rely on
>    exit 8). INST-Q-047 BUILT too (Installer rev 34, INST-039: schema 2's `"path": {add, prompt, default}`; details in
>    docs/installer-plan.md's status). NOTHING BLOCKS IT NOW. Heads-up: schema 2's keys move to American spelling soon
>    (`artefacts` -> `artifacts`, `licence` -> `license`); build after that lands. docs/installer-plan.md is NOT
>    ratified. Claude's position: ratify the plan (PATH default "no", already ratified) and build phase 3 on schema 2.
>    **The architect, 2026-11-01: "pending InstallGen updates"** — PARKED until InstallGen's pending updates land.
>    LANDED 2026-11-01 (Installer rev 35, InstallGen 0.0.5: version 2 American-spelled, `artifacts`/`license`/
>    `--accept-license`): BACK WITH HIM for the ratification. Do NOT build before his word.
>    installer-a4 relayed (2026-11-01): C#Bash is spec 2's FIRST client; InstallGen at E:/Claude/Installer/release (by
>    path, not on PATH); a spec version FREEZES when its first installer ships (INST-038). Plan checked against v2: ALL
>    covered. CORRECTION (same day): sh.exe needs no 2nd payload copy: a single-file `from` with `to` naming a path
>    lands under that name (installer-a4, measured; confirmed here: `{from Bash.exe, to bin/sh.exe}` beside
>    `{from Bash.exe, to bin}` = 3,697,848 bytes, +44 against Bash.exe alone; a 2nd COPY would be 7,199,769). Claude's
>    "locations are folders, so it cannot rename" was inferred from the contract's wording, never tested.
>    ON DISK, the architect's design (2026-11-01): sh.exe a HARD LINK to Bash.exe, re-created and confirmed by the
>    installer on every install, copy as fallback; ASKED of installer-a4 for spec 2. The architect: "We're not shipping
>    until I say so": the installer waits for that feature; never ship (release an installer) without his word.
> 3. Older, still open (see the blocks below; check DECISIONS before acting): the awk suite HANG (rev 360); the rest of
>    arithmetic-error parity (wording, abandoning the line; rev 496 did (( ))); the performance review's R4 items 4-9
>    + OutputEncoding (DECISIONS 2026-10-18 "R4"; no optimization before a pick); output buffering's design talk
>    (interleaving with children); a generic polite web fetcher for local sessions (the architect's "should become a
>    real tool for generic use locally?", DECISIONS "no answer retried once"); deploy.sh's EarlierHelpTables guard
>    (Claude's proposal, rev 469's invariant); PortableBash / the 2.0 host (not started); parked: serial I/O,
>    `compgen -c`; installer phases 3-5: see 2b (INST-Q-046 built 2026-10-31; INST-Q-047 open).
> **SETTLED 2026-10-29..31, do NOT re-open (DECISIONS has each):** dist/sh.exe ships (make's recipes run through it);
> the installer asks about PATH, default NO; a no-#! file found on PATH is NOT run (fix the file); MSYS paths inside
> --opt=/x arguments deferred until a script needs it; `$( )` keeps NULs (rev 72); TZ via ShellClock (IANA %Z numeric:
> documented); diff -y (wide characters count 1: documented); hash -p obeyed (bash builtins excepted); xargs streams
> (GNU's async message order not matched: documented); PATH="$PATH:DIR" works (rev 536). **$PATH's two forms** (rev
> 547, DEPLOYED 549; DECISIONS "GO"/"BUILT: $PATH's two forms"): `/c/x:/f/y` inside, `C:/x;F:/y` (FORWARD slashes, the
> architect's mandate: no backslash ever) at every exit; empty entries kept as given; one-letter relative entry `./A`;
> a colon-list argument converted whole (Git Bash's rule); `$PWD`/`$HOME` stay `C:/x`.
> 2c. (DONE: awk RS other than newline + RT as gawk 5.1, built 563, DEPLOYED 564; not published. The architect's "go"
>    was read as THIS item only: NOT a ratification of the installer plan, 2b stays awaiting.)
> 2d. **AWAITING THE ARCHITECT: a native program drains the in-process stdin it never reads** (koliada-net-73, 2026-10-31:
>    `printf zz | grep -v -F -f <(hg ...)` prints nothing; the substitution's hg ate grep's stdin). The 2026-10-10
>    KNOWN LIMITATION (DECISIONS "`while read -r f; do prog; done < list`...": stages are in-process pipes, a native
>    child is fed by a pump; "fixing that means OS pipes between stages"). GNU and Git Bash leave unread data (measured).
>    Workaround told: `< /dev/null` on the native command. **SPIKE DONE 2026-11-01 ("2/ go")**, reverted, patch in the
>    scratchpad (DECISIONS "SPIKE: give a native child's unread stdin back"): equals Git Bash on all 8 probes (off: 6
>    differ), throughput within noise, suite clean. AWAITING his word to BUILD it (Claude's position: build). Found:
>    a nested C#Bash child's `read` takes a whole pipe (GNU reads a pipe byte-wise); feeding a native child is slow
>    (1M lines into findstr ~250-375 ms vs Git Bash 73): separate items, raised.
>    (The `<( )` backslash path: FIXED rev 567, forward slashes, DEPLOYED 568. The procsub case now
>    counts leftovers in a TEMP of its own: NEVER sweep the shared TEMP, other sessions' live files are there.)
> 2e. **Hard-link identity FIXED rev 579** (installer-a4; stat %h %i %d %D, test -ef, ls -i, find -links/-inum/-samefile;
>    DECISIONS "FIXED: a file's link count, index and device"); deploy next (slot). AWAITING HIS WORD: ls -l's link column
>    (still 1): reading it costs ~17% on a 2000-file ls -l (diagnostic, ~12 us a file). Claude's position: show it (GNU's
>    column, a correctness item), the cost per file is small in absolute terms; his call (performance is his to weigh).
> **NEXT only on his word:** 2d (BUILD the give-back), 2e's ls -l column, the installer (2b: ratify; InstallGen's
> managed hard link INST-Q-051 being built), or a publish of 557-579.
> Nothing else is queued; peers' bug reports follow the rule above.
>
> ## RESUME ANCHOR (rewritten 2026-10-18) — HISTORY: superseded by the 2026-10-31 block above
> Replaces the 2026-10-16 head, which had filled with resolved items; that text is in hg rev 316's
> `PROJECT_CONTEXT.md`, and every item in it is resolved with a DECISIONS entry or carried below. The tail (KNOWN
> LIMITATIONS, SETTLED, DO NOT undo, machine facts) is kept.
>
> **2026-10-27 (session 988ee3e2) — HISTORY (was "RESUME HERE"; superseded by the 2026-10-31 block at the top)** (the list's working notes
> are in hg rev 424's PROJECT_CONTEXT.md). It SUPERSEDES the TRUE STATE block below wherever they differ.
> - **TRUE STATE:** hg tip = rev 450 (this anchor + DECISIONS "DEPLOYED rev 448 ... PUBLISHED ... hg rev 449").
>   **PUBLISHED: GitHub main = git 2876ef9 = hg rev 449** (2026-10-28; compare3 on deployed 448: pipeline 0.080 s, 1.3x
>   WSL, no row loses). **DEPLOYED rev 448** (`1.0.0+hg.a65944c9ec7c 448`, AOT suite 198/0 both modes, battery 216 =
>   baseline; rollback dist/Bash.exe.rev445; 445 = step (c), 442 = step (b), 437 = (g2), 435 = (g1), 433 = step (a)),
>   NOTIFIED. Two untracked files in the root are not ours: BENCHMARK-PROVENANCE.md, "The Windows Shell Tax.url"; leave
>   them. The help check stopped at 41/87 (curl 000 from gnu.org) under rev 440's script: NO cache was kept
>   (DECISIONS "CORRECTION: the help check's first run left NO cache"), so a rerun fetches all 87 (~1 h, unmeasured).
>   GREENLIT 2026-10-28 ("ok, go"): IN BATCHES, `HELP_CHECK_PAGES=15` a run (rev 452), one run every few hours, the
>   first late on 2026-10-28; the cache carries each run on. If a batch of 15 is refused too: STOP, back to the architect.
>   Batch 1 (16:17-16:31): 15 fetched, no refusal; 14 answered 200; FAIL 404 `xargs` -> findutils `.../find_html/Invoking-xargs.html`
>   (WSL's find.info has node "Invoking xargs": the PATH is wrong, not the name; `find`'s Invoking-find.html, same folder, is
>   not fetched yet: it tells whether the folder is wrong). A 404 is not cached, so each batch fetches it again. Do NOT
>   guess a new URL; fix help.json from what the batches show, after the architect's word (a code change + deploy).
>   Batch 2 (19:47-19:58): 15 fetched, no refusal, 0 FAIL; 29 of 87 pages cached, their 53 URLs pass (anchors too);
>   87 URLs on the 58 pages left not checked yet (xargs's not refetched this time). Batch 3 scheduled 22:53.
>   Batch 3 (22:53-23:04): 15 fetched, no refusal, 0 FAIL; 44 of 87 cached; 66 URLs on 43 pages left. It got
>   Job-Control-Builtins.html, the page refused (000) at 10:24 this morning: so not that page. Batch 4 scheduled 02:03.
>   Batch 4 (2026-10-29 02:03-02:04): STOPPED at its FIRST page, 000 (no answer) from sha1sum-invocation.html, rc 3;
>   nothing fetched; still 44 of 87 cached, 66 URLs on 43 pages left. NOTHING SCHEDULED. Cause NOT concluded: a 000 at
>   the first page fits the VPN being off (the architect, 2026-10-28: without it gnu.org does not answer) as well as a
>   block; batches 2-3 (30 pages, 3 h apart) were not refused. The architect: VPN live (not browser-based), "try again?".
>   Batch 4 retry (03:32-03:44): 15 fetched, no refusal, 0 FAIL, sha1sum-invocation.html among them: the 02:03 000 did not
>   repeat (cause unknown; twice now a single 000 that a later run did not see). 59 of 87 cached; 31 URLs on 28 pages
>   left. curl declares Chrome 129 / Windows (UA + Accept only; Schannel TLS): unchanged, it is getting through. Batch 5
>   scheduled 06:47. Rev 459 (the architect: "ok, sounds good"): a no-answer (000) is retried ONCE after 30-90 s; a stop
>   names curl's exit code. AWAITING THE ARCHITECT: his "this should become a real tool for generic use locally?" (a
>   paced, polite fetcher any local session can use); Claude's position and questions in DECISIONS "no answer retried once".
>   2026-10-29 04:4x, the architect: "switch to the packages" + "Go on the plan": batch 5 CANCELLED; coreutils' index
>   lists coreutils.html_node.tar.gz (1 request, 04:41; then the archive, 04:42: all 55 coreutils links + anchors pass
>   offline). Rev 460: the check makes ONE download per GNU manual (~16 downloads in all, not 87 pages), tested locally.
>   The real run WAITS for the architect's word that the VPN is back on (he turned it off at ~04:45 to read his ISP
>   address for the gnu.org email; draft in the session: VPN paragraph left out, his call). VPN back ~04:55.
>   Run (04:56-05:04, 9 downloads): 140/140 passed, BUT a false pass: xargs (404 online in batch 1) passed against the
>   findutils archive. findutils' index (05:05) links `html_node/index.html` (pages flat, NO find_html/ folder) and
>   `find.html_node.tar.gz`. Rev 461: the archive name is READ FROM THE INDEX (kept), a page must be at its own path in
>   the archive. Re-run (05:09-05:11, 2 downloads): 138 pass, FAIL find + xargs (`html_node/find_html/...`: not in the
>   manual). The architect: "yes" -> rev 462: help.json's find + xargs = `.../findutils/manual/html_node/Invoking-find.html`
>   and `.../Invoking-xargs.html`, in Bash/help.json AND this machine's `~/.bash/help.json` (byte-identical now; a
>   written file answers for every name it has, Builtins.Help.cs:7-8, so OTHER machines' files keep the old two).
>   Check from the cache: 140/140, 0 downloads. **DEPLOYED rev 462** (`1.0.0+hg.c26ff088761b 462`, suite 198/0 both
>   modes, battery 216 = baseline; rollback dist/Bash.exe.rev448), NOTIFIED (koliada-net-28, kes-term-a1).
>   AWAITING THE ARCHITECT (raised 2026-10-29): an INSTALLER for 1.x. Ruled 2026-10-20 (DECISIONS: InstallGen, per-user,
>   everything under ~/.bash, ~/.bash/bin/Bash.exe, Authenticode on traction) but as phase 5 of the 2.0 plan, now
>   PortableBash's. RULED 2026-10-29: C#Bash owns ITS installer; InstallGen = E:/Claude/Installer/release (DECISIONS
>   "RULED: C#Bash owns its installer": help.json NOT payload; a plan to ratify first). RULED 2026-10-29: InstallGen
>   learns to REPLACE A FILE IN USE (requested: Installer REGISTER INST-Q-046, its rev 26, with measurements and the
>   trick); C#Bash's installer is BLOCKED on it: plan `docs/installer-plan.md`, not ratified, KEEP IT CURRENT.
>   (Phases 1 and 2 did not wait: both built and released, 2026-10-29.) INST-Q-046 now carries his refinement (Installer rev 27): set-aside files go to ONE `.deleted`
>   folder on the target's drive (a running EXE moves within a drive; across drives it is COPIED and the move says
>   success), swept at the start of every installer run.
>   GREENLIT 2026-10-29 ("fix mv first and then P1 & 2 of the plan"): (1) mv FIXED rev 467 (DECISIONS "FIXED: `mv` to
>   another drive"; NOT deployed: deploy only on his word); (2) P1 release asset: tools/release.sh + publish.sh step 6
>   (dry-run tested; the real test is the next publish); (3) P2 help.json refresh in Bash.exe: BUILT rev 469 (an
>   unedited earlier built-in table is rewritten when help reads it; NOT deployed). INVARIANT: when Bash/help.json
>   changes, add the outgoing table's SHA-256 to `EarlierHelpTables` (Builtins.Help.cs). Claude's proposal, NOT
>   built (deploy.sh is a contract tool): deploy.sh refuses when help.json changed since the deployed rev and the
>   outgoing hash is missing. **DEPLOYED rev 472** (suite 200/0 both modes, battery 216; rollback
>   dist/Bash.exe.rev462). **PUBLISHED 2026-10-29: GitHub main = git ec718e1 = hg rev 473, and the FIRST RELEASE
>   hg-473** (Bash.exe build 472 + SHA-256; checked through the README's latest link). Plan phases 1-2 DONE; 3-5
>   BLOCKED on Installer INST-Q-046.
>   README RESTRUCTURE (2026-10-29): Claude's draft, edited by the architect, Architecture kept in the README at his
>   word; committed rev 476 and PUBLISHED: GitHub main = git 3312e22, release hg-476 (same Bash.exe as hg-473).
>   PUBLISHED 2026-10-30: GitHub main = git 017986f = hg rev 482 (+ README thanks, ARCHITECTURE §15); no release (Bash.exe 472 unchanged; latest = hg-476).
>   **GREENLIT 2026-10-30** (the architect: "Yes, if I don't respond in ~10 mins, move on to the next. Commit and
>   deploy each one?"), in order, each its own test + commit + deploy (peer slot asked, then notified), then ~10 min
>   for his reply before the next: (1) `mv file nodir/` (and cp): FIXED rev 485, DEPLOYED (rollback dist/Bash.exe.rev472), NOT published; (2) `<( )` NOT streaming: NOT a bug, the ratified 2026-09-04 design (rev 487); `exec 4< <(PROGRAM)` may run
>   PROGRAM to completion first [inferred, not investigated; maybe the old unexplained `$( )` stdin]; (3) the "match GNU" batch, ONE deploy at its end (Claude's reading, told 03:39): wc DONE rev 488; cmp DONE rev 489; od DONE rev 490; base64 DONE rev 491; printf %q DONE rev 492; sed l DONE rev 493; split DONE rev 494; GetInt (option values) DONE rev 495; (( )) error DONE rev 496; $( ) NULs AWAITING the architect (FEATURES advertises keeping them); sort+comm DONE rev 497; ADDED to the batch (the architect 2026-10-30, "Yes ... go"): `sh` = dist/sh.exe, a copy deploy.sh makes (no interpreter code; DECISIONS "RULED: `sh`"), rev 498. **DEPLOYED rev 499** (Bash.exe + the first dist/sh.exe; suite 212/0 both modes, battery 216 = baseline;
>   rollback dist/Bash.exe.rev485; all four notified; NOT published). RULED (the architect, 2026-10-30): sh.exe ships
>   although GNU make then runs every recipe without SHELL through it (C#Bash's mandate; builds fixed one at a time);
>   the installer carries sh.exe and is released with each publish (DECISIONS "RULED: dist/sh.exe ships"). Do NOT
>   re-open. NEXT: ~10 min for his reply, then item 4. (was: the "match
>   GNU" batch (list under AWAITING (b) below; one tool at a time); (4) xargs streaming: FIXED rev 503 (case
>   xargs_stream_gnu, 8 mutations red), DEPLOYED rev 503 (suite 213/0 both modes, battery 217; rollback dist/Bash.exe.rev499,
>   dist/sh.exe.rev499; NOT published). THE GREENLIT LIST IS DONE.
>   **GREENLIT 2026-10-30 (the architect: "yes fix, publish, do (unless you have fork, abiguity or inconsistency)"), on
>   Claude's positions below, one tool at a time, commit each, ONE deploy, then PUBLISH:** (a) sed's s flags all checked
>   first, GNU's message + char, then a valid `e` refused; (b) redirection words: brace + pathname expansion, >1 word
>   "ambiguous redirect" rc 1, none the literal word, an impossible Windows name: read "No such file or directory",
>   write "Invalid argument"; (c) m1 BY PATH only: a no-#! text file run by path runs as a script (binary: "cannot
>   execute binary file", 126), `[ -x ]` unchanged (msys: same; checked); (d) m2: `/bin/NAME`, `/usr/bin/NAME` as a
>   command that does not exist on the drive runs NAME; (e) xargs: an EXTERNAL program's batch capped to fit Windows'
>   command line; a too-long command line says "Argument list too long", not "path over 260"; (f) docs/PERFORMANCE.md:
>   the ESDK build timing (esdk-a2's, with its caveats), not the README; (g) `$( )` NULs CLOSED: settled by DECISIONS
>   rev 72 ("a deliberate divergence from bash, in our favour"), no change. **STATE: (a) rev 509, (b) rev 510, (c)-(g)
>   rev 511 (one commit, interleaved in Evaluator.cs), DEPLOYED rev 511 (suite 219/0 both modes, battery 217; rollback
>   dist/Bash.exe.rev503; all notified); **PUBLISHED 2026-10-30: GitHub main = git 87a79e3 = hg rev 513, release hg-513
>   (Bash.exe build 511, SHA-256 checked); the benchmark re-run at 511 (README table updated).** NEXT (bug-fix rule,
>   the architect 2026-10-30 "wait 10 mins and keep going (bug fixes)"): kes-term-a1's two below: FIXED rev 515,
>   DEPLOYED rev 515 (suite 221/0 both modes, battery 217; rollback dist/Bash.exe.rev511); NOT published (GitHub at
>   hg 513). New peer bug reports follow the bug-fix rule (raise + position, ~10 min, then fix).**
>   **GREENLIT 2026-10-30 (the architect: "Ok, fix it"): TZ.** C#Bash ignored TZ everywhere (date, date -r, ls, stat,
>   find -printf; %Tz literal). Claude's design, accepted: ONE resolver (glibc's rules: unset = Windows local; UTC, GMT,
>   UTC0, Etc/UTC = UTC; POSIX `NAME[+-]h[:mm]` = fixed offset, sign WEST; IANA names via TimeZoneInfo; anything else
>   UTC) used by every time-printing tool, + find's %Tz. **DONE: rev 520 (Evaluator/ShellClock.cs), DEPLOYED rev 520
>   (suite 222/0 both modes on the AOT build: IANA names resolve there; battery 217; rollback dist/Bash.exe.rev515).**
>   Not matched (documented): an IANA zone's %Z is numeric (+09). **PUBLISHED 2026-10-30: GitHub main = git 2559b1c
>   = hg rev 522, release hg-522 (Bash.exe build 520, SHA-256 checked; benchmark re-run at 520).** Peer bug reports
>   follow the bug-fix rule. **Backticks in arithmetic** (esdk-a2): FIXED rev 525 (the architect: "go"), DEPLOYED rev
>   525 (suite 223/0 both modes, battery 217; rollback dist/Bash.exe.rev520). NOT published (GitHub at hg 522).
>   esdk-a2 confirmed 525: its four SDK helpers run (rc=0).
>   **`diff -y`** (esdk-a2; the architect: "fix the diff -y first, then publish"): BUILT rev 532, DEPLOYED rev 532
>   (suite 225/0 both modes, battery 217; rollback dist/Bash.exe.rev529). **`hash -p PATH NAME` obeyed**: rev 529.
>   **PUBLISHED 2026-10-30: GitHub main = git 64476f5 = hg rev 533, release hg-533 (Bash.exe build 532, SHA-256
>   checked; benchmark re-run at 532).** Peer bug reports follow the bug-fix rule.
>   **`PATH="$PATH:DIR"` adds DIR** (qa-de): FIXED rev 536 (NormalizePath splits a `;` list's entries again at
>   non-drive colons), DEPLOYED rev 536 (suite 226/0 both modes, battery 217; rollback dist/Bash.exe.rev532). NOT
>   published (GitHub at hg 533). Seven live sessions now (+installer-a4, qa-de, c-parser-ac): ask all of them for
>   each deploy slot.
>   **SPIKE DONE 2026-10-31, AWAITING THE ARCHITECT: $PATH in GNU/MSYS form inside** (DECISIONS "SPIKE: $PATH in
>   GNU/MSYS form"; patch in the scratchpad, tree reverted to 538). The design works: every measurement as designed
>   (IFS=: 48 entries, lookups, Windows children get `C:\...;...`, both Windows-form assignments reach their child
>   exactly, snapshot/BASH_PATH/nested); battery 217. Suite 10 failures, all explained: 2 old-form expectations, 2 a
>   spike bug (empty entries dropped: keep them, `::`), 6 splitting sites not converted (which, Git augmentation,
>   lookup helpers). Caucus, all 7: none reads $PATH as Windows text; esdk-a2 and koliada-net-73 ASSIGN Windows form
>   for children (proven to reach them). Claude: build it (keep empties, the 3 sites, tests, backslashes on exit).
>   **RAISED, bug fixes (kes-term-a1, 2026-10-30, verified against GNU; under the "wait 10 mins and keep going" rule,
>   fixed after the publish):** find -printf ignores widths/flags/precision (`%10s`, `%-6f`, `%.1f`; GNU pads `%05s`
>   with spaces) and prints the directive literally; ls --time-style honours only full-iso (long-iso, iso, +FORMAT,
>   posix-, locale ignored; a bad style accepted, GNU: "invalid argument ... for 'time style'", rc 2). Seen, not in it:
>   ls ignores TZ.
>   m1 FROM PATH: RULED NO (the architect 2026-10-30: "no, it is easy to fix the files!"): a no-#! file found by a
>   bare name on PATH is not run; add a #! line to it. Do NOT re-open. m3 (MSYS paths inside `--opt=/f/a`, `-I/f/b`,
>   `x=/f/c` arguments): RULED DEFERRED (the architect: "concur, wait until demanded"): build it only when a real
>   script needs it. Note: the ESDK CC8051 build now runs on dist/sh.exe
>   and dist/Bash.exe (ESDK DECISIONS 13): every deploy changes it; tell esdk-a2 "done". Raised with it, AWAITING: the
>   Windows cap for an EXTERNAL command's batch (GNU-Linux 131072 > CreateProcess 32767; Git's xargs 24228, MSYS2's
>   24222), and the misleading "path is over 260 characters" for a too-long command line (rc 126).
>   **AWAITING THE ARCHITECT, msys compatibility (esdk-a2, 2026-10-30, verified on 499; do NOT build before he
>   rules):** (m1) a file with no #! run BY PATH is "Permission denied" 126 (IsExecutable: program ext, .sh, #!); msys
>   runs it. (m2) `/bin/sed`, `/usr/bin/env` as COMMANDS: 127 (only #! lines map them by name); buildLib line 14 needs
>   it. (m3) argument conversion: a bare `/x/...` IS converted; `--opt=/f/a`, `-I/f/b`, `x=/f/c` are not (msys 1.0
>   converts all three).
>   **AWAITING, sed (koliada-net-forms-cb, 2026-10-30, verified on 503):** an `s` command's flags are refused one by one:
>   `e` (s///e, unsupported, Builtins.Search.cs:878) hands the WHOLE command to PATH's old UnixUtils sed.exe before a
>   later invalid flag is seen (`s#..#..#31 exclusion` -> "sed.exe: invalid option -- i", exit 4; GNU: "char 31:
>   unknown option to `s'", rc 1); a plain bad flag says "char 0" (GNU: its position). Claude: check all flags first,
>   GNU's message and char, then refuse a valid `e`.
>   **AWAITING, redirection words (esdk-a2, 2026-10-30, verified on 503 against GNU 5.1):** no pathname or brace
>   expansion (`< *.sdk` with one match fails; two matches / `> {c,d}.txt` give no "ambiguous redirect"); a name Windows
>   cannot have (`*`, `?`) gets the raw .NET message with a backslash path, a quoted `"*.sdk"` too (GNU: "No such file
>   or directory"); no match on a write: GNU makes a file literally `*.none`, Windows cannot. Claude: expand as bash
>   (brace, glob; >1 word "ambiguous redirect", rc 1; none: the literal word), reads of an impossible name "No such
>   file or directory", writes "Invalid argument".
>   Claude's position: first a GitHub Release asset per publish (Bash.exe + SHA-256), then the installer (rename the
>   running exe aside; write the claude.cmd start file, not a global CLAUDE_CODE_GIT_BASH_PATH: #94077; never
>   overwrite the user's help.json; uninstall).
>   Batches are one-shot CronCreate jobs in THIS session only (gone if it ends): a new session re-schedules by hand. NOTHING GREENLIT IS LEFT: the next step is the architect's steer.
> - **Scope (the architect):** PortableBash is a separate session; here C#Bash user support only.
> - **DONE this session (DECISIONS 2026-10-27 has each, with measurements; do NOT re-open):** before 404: tail/head over
>   2 GiB, help/--help -> GNU pages (help.json), enable, the unserviced log, wc + checksums, THE SHARED BYTE LAYER
>   (Builtins.Bytes.cs) with cmp/od/hexdump/base64/split/tac on it. The greenlit list, each its own commit + deploy:
>   406 split's suffix widens/stops (was DATA LOSS); 408 the output encoder carries surrogate pairs (CarryEncoder;
>   emoji broke past 8192 chars); 410 sed streams (SedInput/SedOut/SedShared; GNU's per-line newline flags; q ends the
>   run; w files once; -i = temp file + File.Replace); 412 uniq (coreutils' -d/-u/-D); 414 comm (--total, -z, the order
>   check); 416 paste (`paste - -`); 418 tail -f (it DUPLICATED a busy writer's lines); 420 tee (here-doc pairs; 8 KiB
>   pipe reads, measured); 422 fold + strings pooled (tr kept, measured); 424 head -n N's missing newline (shared line
>   reader kept: plan revised, measured). Shared helpers added: ShellEncoding.ReadRecord / LfReader.ReadRecord.
> - **Deliberate differences from GNU (stated in DECISIONS; do not "fix"):** on a PIPE, sed q / head -n leave the next
>   command exactly the next line (GNU: whatever its block read left); sed `$F` after a lookahead names the line's
>   file; comm -i kept (C#Bash's own); `tee /dev/stdout` with stdout a file writes two copies (Linux reopens it).
> - **DONE (was GREENLIT 2026-10-28; (1) rev 441, (2) 442, (3) 445 + 447, published hg 449) (the architect: "I'd do 1 first ... then 2.'; Yes and 3 then publish?")**, in order, each its own
>   test + commit + deploy (`bash tools/deploy.sh < /dev/null`) + notice: (1) the runner gives each case stdin NUL in
>   console mode too (item (h)); (2) buffering step (b): pipeline-stage pipes; (3) step (c): C#Bash's own stdout when not
>   a console (flush before any child inheriting it); then PUBLISH (compare3 on the deployed build when ListAgents shows
>   the peers idle, or after asking them for a clear slot; never ask the architect; memory publish-at-end-of-run).
> - **AWAITING THE ARCHITECT (do NOT start; each with Claude's position).** The architect, 2026-10-28: "Lets do 2 & 3 and then 6" = (c) the output buffering (design talk first), (d) the pipe read size (measure), then (g) the two held bugs.
>   (a) PUBLISH: DONE 2026-10-28 (git 9a5a95c = hg 426; DECISIONS "PUBLISHED ... hg rev 426"; a clean benchmark, the
>   architect confirms). Three expected files are CRLF in hg (fieldutils, path_lookup, unserviced_log): harmless, the runner
>   ignores line endings (DECISIONS "CORRECTION ... CR expected files"); converted to LF in hg, rev 429 (no push).
>   (b) the ruled, unstarted **"match GNU" item**: wc -w printable runs, -m invalid bytes, -L display width, padding;
>   cmp's EOF text and -l layout; od -j addresses; base64 -w 0's newline, -d dropping spaces/CR, -i ignored; printf %q
>   escaping '='; sed `l` not wrapped at 70; split -l/-b x|0|-1|'' accepted (one piece, rc 0; -b x falls through to the
>   PATH split); `Opts.GetInt` takes a bad value as the default (other tools unsurveyed); `$( )` keeps NULs (bash drops
>   them); sort + comm order is UTF-16 units, GNU's C locale bytes (change BOTH or neither).
>   (c) AGREED + GO 2026-10-28 (DECISIONS "buffered output to redirected files"): step (a) file redirects BUILT + DEPLOYED rev 433 (sed 20 MB to a file 5.8x faster; DECISIONS "BUILT step (a)"); step (b) pipes BUILT + DEPLOYED rev 442 (2x; DECISIONS "BUILT step (b)"); step (c) own stdout BUILT + DEPLOYED rev 445 with the stderr-never-buffered fix (433-442 wrote a byte tool's error late through 2>&1); then (b) pipes, (c) own stdout. Was RAISED: line output to a redirected FILE is ~5.8 MB/s vs ~23 MB/s to a pipe (the shell's file writer flushes
>   each write; every line tool; uniq -D in-process is slower than the PATH uniq.exe was for this reason). Position:
>   buffer non-terminal output and flush at command end; needs a design talk (interleaving with children).
>   (d) DONE 2026-10-28, measured, no change (DECISIONS "cat, wc and the checksums keep 64 KiB reads"): 8 KiB is slower for them. Was: the byte tools read whole 64 KiB blocks from pipes; tee measured 8 KiB reads 22%
>   faster on `cat f | tee g > h`. Position: measure cat/wc at 8 KiB before changing anything.
>   (e) xargs streaming (reads all input first; its own change). (f) `bash tools/check-help-urls.sh`: RESOLVED 2026-10-29: gnu.org lifted the
>   ban on the architect's mail; its promises are in the tool (rev 479: honest User-Agent, robots.txt, one download per
>   manual, only when the table changes); 140/140 pass; KEEP THEM (DECISIONS "gnu.org LIFTED THE BAN"). VPN off.
>   (g) item 6: (g1) BUILT + DEPLOYED rev 435 (DECISIONS "`<<` inside an unquoted `$(( ))`"); (g2) sed BUILT + DEPLOYED rev 437 (DECISIONS "sed's empty regex"). Item 6 DONE. Findings (GNU vs 424, measured 2026-10-28): (g1) an UNQUOTED
>   `$(( a << b ))` (assignment, argument, declare; with or without parentheses) computes right but makes the NEXT line
>   a syntax error; quoted "$(( ))" and `>>` are fine (the lexer queues a HeredocPending for `<<` inside an unquoted
>   `$(( ))`: Lexer.cs, line 8's rule). (g2) sed's empty regex is not implemented: every `s//x/`, `/re/s//x/` fails "no
>   previous regular expression"; GNU uses the last regex EXECUTED (address or s, dynamic, kept across files), and only
>   with none fails so, rc 1. Also found: `(( y = (y) <<= 1 )) 2>/dev/null` prints its error anyway (parse time) and rc 2
>   (GNU: silent, rc 1) -> the "match GNU" item.
>   (h) DONE rev 441 (DECISIONS "the console-mode test runner gives each case an empty, closed stdin"). Was RAISED: the console-mode suite hands each case
>   the runner's own stdin; a run whose stdin never ends hangs on a case that reads it (awk.sh: 37 min). Position: NUL
>   stdin per case in console mode (contract runner: his call); meanwhile start the suite and deploys `< /dev/null`.
>   Also unexplained: in this session's shell a child inside `$( )` saw a stdin that never ended.
> - **NOT moving (stated; do not re-litigate):** sort, diff, jq, mapfile (need all input).
> - **How tests were made here (keep doing it):** GNU expected via `wsl.exe -e bash /mnt/f/.../tests/cases/X.sh
>   < /dev/null 2>/dev/null > tests/expected/X.out`; C#Bash run as the runner runs it (`BASH_UNSERVICED_LOG=/dev/null
>   $exe 'cases\X.sh'` from tests/); 2 GiB inputs as SPARSE files (fsutil / truncate), never real ones in the suite;
>   a guard case proven to fail once by a deliberate mutation; `hg add` new cases; check the case NAME is free first.
>
> **TRUE STATE (rewritten 2026-10-20, end of session f1b9f797, context nearly exhausted):**
> - **hg tip = rev 394 (this anchor), working tree clean. DEPLOYED rev 373** (`1.0.0+hg.ad15d9441fb0 373`, rollback
>   `dist/Bash.exe.rev324`) **and NOTIFIED** (the architect's "yes": all nine sessions, guy-85 included).
>   **PUBLISHED: GitHub csharpBash main = git `0a8eef7` = hg rev 366**; revs 367-394 NOT published (the deploy.sh and
>   test fixes, the docs on WSL / Git / MSYS, the module decisions, the PortableBash move): publish only on his word.
>   This session's C#Bash work: deploy.sh no longer needs cygpath (369); the tests no longer need Git (373: a case whose
>   program is missing prints `SKIP: <reason>`, the runner names it; battery baseline 216); README "What the build and
>   the tests use" and IMPLEMENTATION §11 Tooling (375). DECISIONS 2026-10-20 has each.
> - **THE MODULE WORK MOVED TO PortableBash (F:/Koliada/Tools/PortableBash; read ITS anchor for it).** Here, what stays:
>   C#Bash becomes a Windows HOST of the module contract on its hg branch `2.0` (PortableBash's plan step 4; not
>   started; waits for the architect's ratification of PortableBash's plan and spec), and legacy once xpBash (the
>   PortableBash shell) exists. docs/module-contract.md, docs/module-spec.md and docs/v2-plan.md here are FROZEN copies
>   (rev 391), kept because DECISIONS entries cite them; the live ones are PortableBash's.
>   Outside the repo: the global
>   `C:/Users/guy/.claude/CLAUDE.md`'s C#Bash `hash -r` line (now "after installing any tool"), committed in its git
>   repository as `65ecb3b` (the architect allowed git there, 2026-10-19; three other changes in that repository are
>   not ours, left alone). Untracked, leave both: `BENCHMARK-PROVENANCE.md` (not to be committed),
>   `The Windows Shell Tax.url` (not ours).
> - DONE 2026-10-19 before the red team (the architect directing each step): the benchmark's provenance (README
>   "Benchmark provenance", rev 333); rev 335 (Git reached only by compare3 and publish.sh: the battery against WSL's
>   GNU bash, the `-n` corpus and the df check run in WSL's bash); outside the repo: the no-windows hook's false
>   positives (`~/.claude/hooks/no-windows`, its own hg rev 4; RULED "hook - keep it": an exe path handed to a SCRIPT
>   stays flagged, `headless-exe` vouches) and the user Path's trailing `;` (removed; the old value is in the old
>   session's scratchpad, `userpath-before.txt`). DECISIONS has each.
> - **THE RED TEAM ON REVS 307-316** (DECISIONS 2026-10-19 "RED TEAM (revs 307-316…)": findings, repros; probe scripts
>   in the old session's scratchpad `F:/TEMP/claude/F--Koliada-Tools-bash/a6218fb2-86a7-48c3-bedd-2cb7a1a89778/scratchpad/redteam/work/`).
>   RULED (the architect): "work through the HIGH list (in your order), then the rest. each fix and commit in turn; go".
>   DONE, one commit and one suite case each (do NOT re-open; DECISIONS has each): HIGH F4 `.bat` arguments 337, F5
>   quoted `~` 338, F1 a subshell's `n>&-` 339, F2 `read -u` read-ahead 340, concurrent `>>` 342, F3 MSYS `>> f 2>> f`
>   343, `find` falling back to find.exe 344; MED F6 readlink/realpath 346, F7 find -execdir 347, F8 which 348, F9
>   env -S and `#!` options 349, F10 cwd of 259 350, source devices 351, export -f 352, `$((x))` with x='1+' 353; LOW
>   F13 path through a file 355, F16 mktemp suffix 356, F11 set -x details 358, F12 set -x compound 360. Also: 341
>   (case files 337-340 had missed `hg add`), 357 (flaky `traps_debug_return`: CPU-time figures), 359 (sed: a `[` in
>   a replacement swallowed the delimiter; found beside F11).
> - **REMAINING of that list (greenlit as "the rest", but the architect PAUSED at "1/" on 2026-10-19 and will steer
>   after the restart: do NOT resume without that steer):** F14 `hash -t`/`-d` against a relative PATH entry; F15 a
>   directory as `#!` interpreter ("No such file", GNU "Permission denied"); the older LOWs: `hash -p /abs name` not
>   obeyed; `{fd}>` and `4>&3-` unsupported; a text file named `.exe` gives 127 with a literal `%1` (bash 126).
> - **AWAITING THE ARCHITECT (do NOT derive, do NOT start):**
>   (a) **the `awk` suite HANG** (DECISIONS rev 360 entry, "HANG, OPEN"): one console-mode suite run hung ~2.5 h on
>   `cases\awk.sh` (no child process); 80 direct runs (this build, 324) never hung. Put to the architect, who took only
>   "1/" (commit F12). Open: a console-mode per-case timeout in run-tests.ps1 (a contract tool: the architect's call);
>   a reproduction loop under the runner's conditions with a stack dump (dotnet-dump is not installed: ask first).
>   (b) **arithmetic error parity** (DECISIONS rev 353 entry): the message wording, GNU abandoning the rest of the line,
>   `(( 1+ ))` 2 here against 1, errors escaping a redirected subshell or group. Claude: fix as one item.
>   (c) DONE 2026-10-20 (rev 373, deployed): the Git-dependent tests (DECISIONS "FIXED: the tests no longer need Git").
>   (d) **Utility modules: see PortableBash** (F:/Koliada/Tools/PortableBash, its anchor). In short: RULED here on
>   2026-10-20 and carried there (DECISIONS here up to "RULED: PortableBash"; there, imported verbatim and continued):
>   PortableBash = the contract (`csb_` names) + Zig modules + xpBash (the shell, executable `bash`; once "zigBash");
>   C#Bash a Windows host, legacy once xpBash exists; built-ins first, modules after; MSYS a bridge module; runtime
>   sharing PARKED (the architect's alternate-runtime project). C#Bash's part, NOT started: the host on branch `2.0`,
>   after PortableBash's design record, spec and architecture are ratified, together (2026-10-20: the first two rebuilt
>   and an initial architecture drafted in PortableBash's working tree; ruled there: PortableBash's own standard
>   library, one shared runtime in Zig; PortableBash's anchor has the state).
>   (e) RULED 2026-10-30 (DECISIONS "RULED: `sh`"): `sh` = a copy of the build named sh.exe beside Bash.exe, made by
>   deploy.sh (and the installer, phase 3); bash's default mode, silently; no interpreter code. Do NOT re-open.
>   (f) Raised: the battery in deploy.sh tests the managed Release build, not the shipped AOT one; Claude: give
>   run-compat.ps1 `-Interpreter` and run it on the staged binary (falsifier in DECISIONS "DEPLOY REFUSED (rev 369)").
>   NOT MSYS in C#Bash, NOT msys64 as a test reference (the architect, 2026-10-20; do NOT re-propose).
>   (g) Found 2026-10-20: `tests/bench/claudecall.sh` (a contract tool) still needs `cygpath` (Git's), so it runs only
>   from Git Bash now; deploy.sh's was removed (rev 369). Documented (README, IMPLEMENTATION §11); not changed.
> - **Verification, as done for every fix (keep it):** a case, red on deployed 373, GNU bash via WSL as the expected
>   where possible; check the case NAME IS FREE first (a Write overwrote `xtrace_compound.sh` once; restored) and `hg
>   add` it; `dotnet build -c Release Bash`; suite `powershell.exe -NoProfile -ExecutionPolicy Bypass -File
>   tests/run-tests.ps1 -NoBuild` and again with `-Detached`; battery `tests/compat/run-compat.ps1 -NoBuild`; a DECISIONS
>   entry; commit. Expected now: suite 175 passed, 0 failed, 9 skipped (8 for a missing program, icu_lazy AOT only) of
>   184 on the Release build (176 passed, 8 skipped on AOT); battery 216/237, baseline 216.
> - **After the restart, check first:** `type -a bash` names dist/Bash.exe first and no PortableGit entry is on PATH.
>   The old session began before Git left the Windows PATH: its bare `bash` was Git Bash 4.4 and `perl`/`tar` Git's,
>   so it stripped PortableGit from PATH in every call; a session started after needs none of that.
> - `dist/Bash.exe` (rev 373) was told to (2026-10-20): gps-time-2c, adc-framework-d8, msp430-a2, nupkg-28,
>   koliada-net-7c, daq-fe, guy-97, guy-85, ananta-f5. A Claude call ~11 ms; compare3 startup 8.9 ms against Git Bash's
>   23.6 ms (2026-10-19 18:45, deployed 324).
> - The architect starts Claude Code through a start file (README "Start Claude Code with no PATH of its own"):
>   `BASH_PATH=%PATH%`, `CLAUDE_CODE_GIT_BASH_PATH=F:/Koliada/Tools/bash/dist/Bash.exe`, `PATH=F:/Koliada/Tools/bash/dist`.
>   claude.exe's PATH is `dist`; the shell's is the full Windows PATH. A session whose Bash PATH is `dist` alone was
>   not started that way: `hg` is then `C:/Program Files/TortoiseHg/hg.exe`, and the build, deploy, publish and
>   bench tools need the full PATH handed to them. The status line runs `C:/Windows/py.exe` (claude.exe has no PATH).
>
> **DONE 2026-10-16 (do NOT re-open; DECISIONS has each):** review R1 (a Claude call's anatomy) · lazy binding of
> ws2_32/iphlpapi/secur32 (rev 277, kept) · `BASH_PATH` + the command map (`~/.bash/commands`, one file per PATH
> value; hits from every lookup; misses recorded and obeyed by `hash name` alone, an EARLIER process's; touched on
> read hourly, pruned after 30 days unused): a Claude call ~16 ms, was ~31 · the exit trace (exit ~0.25 ms as any
> AOT program; the ~3 ms extra is start-up; R1's "+3 ms exit" was the timing switch itself) · `a[k]+=v` (rev 285) ·
> README reworked (revs 287, 289).
>
> **DO NOT UNDO / DO NOT DERIVE:** the map's folder (`~/.bash/commands`: the architect's call, not AppData) ·
> "only `hash` records and obeys misses" (Claude's call, delegated; falsifier in DECISIONS) · `BASH_PATH` removed
> from the process environment at startup (a nested shell keeps its parent's PATH) · no change to `$BASH_COMMAND`
> for compound commands without raising it · namerefs (`local -n`) and shopts localvar_inherit/unset: out of scope.
>
> **DONE 2026-10-17/18 (do NOT re-open; DECISIONS has each), all deployed in rev 316:** the four defects (PATH `#!`
> scripts run, no cwd script by bare name; `hash -d`; relative paths from the shell's cwd; PS4, `$EPOCHREALTIME`) ·
> background jobs in their own directory · no empty PATH entry reaches Windows · C#Bash's lookup the only authority
> (Windows' launcher never searches the cwd) · a subshell's `exec` ends with it · eight smaller GNU differences and the
> `hash` crash · the red team's lookup findings (`~` entries, `/f/x` `\x` `C:x`, a child's environment = the exported
> variables, missing interpreters, cmd.exe by a `/` path) · MSYS tools under an inherited `>>` · set -x as bash
> (assignments, `++`, quoting, PS4 escapes, compound commands) · long paths (`cd` via the longPathAware manifest; the
> Windows limit said) · RULED: only .com .exe .bat .cmd (and .sh, #!) are programs; `..` after a junction stays
> lexical; the shell's `$PATH` keeps empty entries as given.
>
> **GREENLIT (the architect, 2026-10-19: "your next, go"; "add 'Recorded' and 'finished jobs' to list"), in order:**
> 1. DONE (documented, 2026-10-19): `type -a bash` listed Git's `usr/bin/bash.exe` first while `bash` ran C#Bash: a
>    remembered hit hides a same-named program added later earlier on PATH until `hash -r`. README says so; no code
>    fix unless documenting proves insufficient (DECISIONS 2026-10-19 "DOCUMENTED: a remembered hit").
> 2. The recorded items (item 4 below), the architect's order "commit, no-windows hook, trailing ';' and then
>    red-team - go": DONE the hook (its hg rev 4; DECISIONS 2026-10-19 "FIXED (outside the repo)"); DONE the user
>    Path's trailing `;`; DONE the red-team pass on revs 307-316 (its findings: TRUE STATE above). RULED (the
>    architect, "hook - keep it"): an exe path given to a SCRIPT stays flagged by the hook; `headless-exe` vouches.
> 3. Finished jobs kept in the table until reported, as bash (item 3 below).
> Settled 2026-10-19 (the architect): Git Bash's own oddities are not ours; transient slowdowns are most likely other
> load on the machine; the LinkedIn article stays as published (it links to the code).
>
> **AWAITING THE ARCHITECT (do NOT derive; Claude's positions are proposals):**
> 1. The performance review is DONE (R2, R3, R4 in DECISIONS 2026-10-18). The architect picked R4's 1-3 ("1, 2, 3
>    concur; go, deploy, notify, publish"): BUILT (DECISIONS "BUILT (R4 picks 1-3)"): icu.dll loads only when needed,
>    the `[[ ]]` trace text only under set -x, the start-up split; deployed rev 320, published rev 321. Then ("ok,
>    your recommendations; go") BUILT and deployed in rev 324 (DECISIONS "BUILT (the split's candidates…)"): the Git-tools probe
>    (mingw64/bin, slash-blind compare), PPID's pseudo-handle, the invariant culture (U+2212), printf's inf/nan.
>    Then ("Awk - your way") BUILT: the in-process awk never runs a program twice (literal formats and RS refused at
>    parse time, a refusal while running loud, 2) and out-of-range numbers as gawk 5.1 (DECISIONS "RULED + BUILT: the
>    in-process awk never runs a program twice"). AWAITING the architect: R4's 4-9 (held: calls are start-up bound)
>    and OutputEncoding 0.25 ms. NO optimisation code before a pick.
> 2. Parked, not greenlit: serial I/O (COMn as a device file + `stty`, "to discuss"); `compgen -c` scanning PATH.
>    (The battery's reference moved to GNU: DONE 2026-10-19, WSL's bash.)
> 3. Not raised (measured 2026-10-12): bash keeps finished jobs in its table until it reports them (`jobs` lists
>    them as Done, numbers keep counting); C#Bash's `wait` removes them.
>
> 4. DONE 2026-10-19: the independent red-team pass on revs 307-316 (its findings and their fixes: TRUE STATE above);
>    the no-windows hook's false positive (`Start-Process … -NoNewWindow` flagged when the flag follows a `$( )`) and
>    the user Path's trailing `;`.
>
> **RULES:** deploy only on "deploy and notify"; publish only on "publish" / "push".
>
> **KNOWN LIMITATIONS (documented, not raised for action):**
> - Windows starts no program whose path is over 260 characters, or whose working directory is over 258 (cmd
>   neither): C#Bash says so, 126 (the 259 case fixed 2026-10-19, rev 350); the shell itself can `cd` there
>   (longPathAware manifest, 2026-10-17). Win32 drops a trailing dot or
>   space from a file name: command lookup refuses `s1.`, but `cat s1.` reads `s1` (every file operation).
> - Glob and brace quoting is tracked per field, not per character: `{x\,y,z}`, `"*"*` and `\**`
>   treat the quoted metacharacter as live. A fix needs its own escape marker, not backslash.
> - A PIPE into a loop (`producer | while read; do prog; done`) is pumped into `prog`: what `prog`
>   does not read (a one-line `read`) is lost to the loop. Pipeline stages are in-process pipes, so
>   fixing it needs OS pipes between stages (DECISIONS "`while read …` ended after one line").
> - bash parses `[[ $x == @(a|b) ]]` with extglob off; C#Bash rejects it (69 of Ubuntu's 912
>   bash-completion scripts), part of extglob being unsupported (DECISIONS 2026-09-04).
> - bash numbers a simple command from the line where its second word ends, so an error inside a
>   multi-line `x=$(…)` is reported a few lines later in bash than in C#Bash (not imitated).
> - Under Claude Code, an external that reads stdin, in a command containing `<`, blocks: Claude Code
>   leaves stdin an open pipe. Give it `< /dev/null`. Not ours.
> - With no console, a child reading `CONIN$` waits invisibly (accepted 2026-09-14). The GUI-child
>   100 ms attach spin is unmeasured.
> - Loud by design: `>( )` is rejected at parse time; awk outside its subset, unsupported options and
>   `ps` fields beyond pid/ppid/comm/args fail loudly or fall through to a PATH tool; awk falls through only
>   before its program starts (a refusal met while it runs is loud, 2: never a second run, 2026-10-18).
> - A UNC path to a local drive is correct but very slow for tools doing many file operations (2026-09-11).
> - CRLF in script text is tolerated, on purpose.
> - The compat battery's reference is WSL's GNU bash (`wsl.exe -e bash`) since 2026-10-19 (the architect: Git is
>   reached nowhere but the benchmark and `tools/publish.sh`): 222 pass, 15 differ of 237, new baseline 222. The 15
>   are Windows against Linux (`$OSTYPE`, drive and UNC paths, `dotnet`, TEMP, a CRLF `bc.exe` on PATH) or C#Bash
>   gaps; the probes about Windows itself (1, 125-127, 131-133, 161, 227, 233) can no longer pass by construction.
>
> **SETTLED, do NOT re-litigate:**
> - Goal order (DECISIONS 2026-10-03): 1 C#Bash for itself, on Windows; 2 no PowerShell for anything
>   not Windows-dependent (in scope if the COMMAND needs PowerShell today, out of scope if the OUTPUT
>   is Windows-specific); 3 a seamlessly faster Claude, achieved, so maintain it. Goal 3 against 1-2
>   "depends on circumstance": surface each collision with numbers. Git Bash is not a target.
> - Where behaviour is open, match GNU bash + coreutils on Linux (live reference: `wsl.exe -e bash`).
> - hg is the development VCS. git and GitHub sync ONLY on a push; until then git shows the docs as
>   modified and build stamps show `+`. Regenerate `MERCURIAL_HISTORY.md` and `mercurial-history.hg`
>   before each push.
> - **Repetitive tools are CONTRACTS (the architect, 2026-10-12: "repetitive tools here need to be
>   contracts, period").** A check that is run more than once lives in the repo, runs one way, and
>   is invoked as written: never rebuilt from memory, a transcript, or a scratch directory. The three:
>   `tests/bench/compare3.sh [--build | --cs <exe>]` (the benchmark; `--build` is THE way to measure
>   an undeployed rev), `tests/corpus/run-n.sh` (the `-n` corpus), `tests/compat/run-compat.ps1`
>   (the battery; no `-Reference` needed), `tools/deploy.sh` (on "deploy": publish to dist.staging,
>   suite both modes + battery on it, rename-and-swap into dist, rollback `dist/Bash.exe.rev<old>`),
>   `tools/publish.sh <msg> <token-file>` (on "push": needs a compare3 run on the deployed build and
>   the committed doc review; regenerates the history files, stages exactly hg's files, pushes,
>   verifies). All run as their headers say: run-n.sh and tests/df/compare-wsl.sh in WSL's bash
>   (`wsl.exe -e bash <script>`), the .ps1 tools in PowerShell, compare3.sh in Git Bash (the one place
>   Git's bash is reached), deploy.sh and publish.sh in any bash.
> - The benchmark is `tests/bench/compare3.sh`, run unmodified from Git Bash; its startup
>   row is the median of 5 samples since 2026-10-10 (ratified: "Median of 5 sounds fair"). Method
>   changes are the architect's call.
> - Path form: forward-slash Windows form in both directions (DECISIONS 2026-09-11/12).
> - Steroids: not active, no ruling; do not ask.
>
> **DO NOT undo:**
> - The console-less test is `GetConsoleCP()==0` (`GetConsoleWindow()==0` is wrong, measured).
> - `run-tests.ps1 -Interpreter` (`-Exe` collides with `$exe`).
> - `LfReader`: never wrap a pipe in a `StreamReader` under it (+48.8 % pipeline stall); never call
>   `TextReader.ReadLine` in a tool (it ends lines at CR); call `CurrentRawStdin` once.
> - `TranslatePath` resolves relative paths only for stages that moved; never test a dup-redirect's
>   translated target (`2>&1` broke that way).
> - `ExpandOperand` works from the RAW text; the word parser loses `\*`.
>
> **Machine facts (do NOT "fix"):** Since 2026-10-19 Git's two `bash.exe` files have their real names again
> (`F:/Tools/PortableGit/bin/bash.exe`, the redirect Claude Code starts, and `usr/bin/bash.exe`), and Git
> (`F:\Tools\PortableGit\bin`) is off the Windows PATH (the architect), so nothing pre-empts C#Bash by name in a
> process started since; a session started before keeps Git's folders on its PATH. From 2026-09-13/14 to 2026-10-19
> both were renamed `_bash.exe` (the workaround for Claude Code issue #94077). `System32\bash.exe` (WSL) was moved
> away: reach WSL with `wsl.exe -e bash`. Run Git Bash scripts through the redirect:
> `F:/Tools/PortableGit/bin/bash.exe script`. Claude Code sets `NoDefaultCurrentDirectoryInExePath=1`.
>
> **The global CLAUDE.md is CLAUDE'S file** (the architect, 2026-10-17: "it is _not_ my file, it is
> 'claudes'"): fix a stale line there directly and commit it (`~/.claude` is a git repo). Done
> 2026-10-17, git `4ef2f2e`: the C#Bash limits re-checked on rev 286 (UNC globs expand, awk's 3-argument
> `match()` works, two new limits), the start-file arrangement added, the obsolete launcher wording gone.

## Purpose
A standalone Windows bash interpreter written in C#. Targets a bash subset: full POSIX core plus the most-used bashisms (`[[ ]]`, arrays, `local`, arithmetic expansion, brace expansion).

The goal order (DECISIONS 2026-10-03):
1. A good shell for its own sake, on Windows.
2. Replace PowerShell for everything that is not Windows-dependent.
3. Keep Claude Code seamlessly faster. That is achieved; maintain it.

Git Bash is a reference, not a target.

## Documentation set
Four canonical docs at the repository root, each with a distinct job (see each file's header
for its maintenance contract):
- **`PROJECT_CONTEXT.md`** (this file) — what exists now / what's next (high-churn status).
- **`DECISIONS.md`** — why each choice was made (append-only).
- **`ARCHITECTURE.md`** — how the system is designed; conceptual model + 5 SVG diagrams.
  *Locked by default* — touched only on structural change.
- **`IMPLEMENTATION.md`** — where each concept lives in code (class/method map + end-to-end
  walk-through). Tracks the code surface; updated on any surface-texture change.

Diagrams and the bash-startup reference live in `docs/`.

**For readers of the repository** (2026-10-29, the architect: the README "should be highlights that are easily
digested (by a human). Details into (an)other doc(s)"): `README.md` is the highlights (what it is, download, the
benchmark table, architecture, Claude Code in three steps, what you get, what it won't do, testing); the detail is
in `docs/USING.md` (setup, start file, tips, startup and lookup, help, the request log), `docs/FEATURES.md` (the
language, every built-in command), `docs/PERFORMANCE.md` (method, caveats, a call's cost, benchmark provenance) and
`docs/DEVELOPING.md` (build, test, tooling, layout, Mercurial). Publish's doc review updates the README's table AND
docs/PERFORMANCE.md's prose (tools/publish.sh header).

**`KNOWN_ISSUES.md`** (2026-11-07, the architect: installed "right next to" `~/.bash/unserviced.jsonl`, produced,
carried forward, updated and installed with every publish by this session): the known issues of a build, for the
sessions that run it (the one source ~/.claude/CLAUDE.md points to). Sections: Open (wrong answers, each measured
against GNU, with the build), Limits (by design or Windows'), Fixed since the latest release (each with the build
that fixed it). KEEP IT IN THE BUG FLOW: a bug raised or found gets an Open entry; its fix moves it to "Fixed since"
with the build; at a publish, "Fixed since" names that release and the next cycle starts a new one. tools/installer.sh
stamps its "**This copy:**" line with the build and checks the sandboxed install; tools/release.sh checks this
machine's ~/.bash/KNOWN_ISSUES.md names the released build.

## Architecture
```
<repo root>/
  README.md            ← overview, features, embedded-command list
  ARCHITECTURE.md / IMPLEMENTATION.md / PROJECT_CONTEXT.md / DECISIONS.md  ← doc set
  MERCURIAL_HISTORY.md ← exported hg log    mercurial-history.hg ← full hg bundle
  moosh-all-the-way-down.md / .png  ← the companion article (published on LinkedIn) + its art
  docs/                ← 5 architecture SVGs + bash-startup-reference.md
  Bash/                ← interpreter source + Bash.csproj
    app.manifest         ← longPathAware (cd into directories over 260 characters), asInvoker, Windows 10
    Program.cs           ← REPL entry point
    Lexer/
      Lexer.cs           ← character stream → token stream
      Token.cs           ← Token record
      TokenType.cs       ← TokenType enum
      LexException.cs    ← lex error type
    Parser/              ← token stream → AST (Parser.cs, Nodes.cs)
    Evaluator/           ← AST → execution (Evaluator, WordExpander, ArithParser, Builtins,
                           Builtins.Shell [shell builtins proper], ShellEnvironment, ShellOptions,
                           Glob [pattern matching + pathname expansion], Printf [bash printf],
                           FileTests [test/[[ file primaries])
    IO/
      LineEditor.cs      ← readline-style editor (cursor, editing, history nav, tab)
      History.cs         ← command history + ~/.bash_history persistence
      CompletionEngine.cs← command (builtin/func/PATH) + filename + variable completion
      PromptExpander.cs  ← PS1/PS2 backslash-escape + promptvars expansion
  tests/               ← run-tests.sh + cases.tsv + cases/ + expected/
  tools/               ← deploy.sh, publish.sh, release.sh, installer.sh, publish-aot.cmd, benchtimer/ (the
                         benchmark's CreateProcessW launcher and its --sieve baseline), check-help-urls.sh, bench.csx and attrib.csx (older harnesses)
  Bash.sln
```

`Program.cs` parses invocation flags bash-style (options in any order before the first
non-option, combined short flags, `--`; `-c` takes the first non-option as the command
string; `-l`/`--login`, `-i`, `-s`, `-o opt`, `-O shopt`, `-e/-u/-x/…`, `--norc`,
`--noprofile`, `--rcfile`, `--version`, `--help`), sources the appropriate startup files
(login: /etc/profile + ~/.bash_profile|.bash_login|.profile; interactive:
/etc/bash.bashrc + ~/.bashrc; non-interactive: $BASH_ENV), sets defaults (BASH_VERSION,
PS1=`\s-\v\$ `, PS2=`> `), then either runs the `-c` string, the script file, a
**non-interactive stdin script** (stdin redirected, no `-i`: no prompts, no editor), or the
REPL: PROMPT_COMMAND → expand PS1 via `PromptExpander` → `editor.ReadLine`. Startup files
are sourced through `Evaluator.SourceFile`; `-c`/scripts run via `Evaluator.RunString`
(syntax error → `bash: <origin>: line N: …`, status 2).

## Pending Actions
> Note: the phase numbering below is the original plan (an early handoff file with a later numbering,
> BASH_PROJECT_HANDOFF.md, is no longer in the repository). Status here is reconciled against the source.
- [x] Phase 1 — Lexer + token stream
- [x] Phase 2 — Parser → AST (commands, pipes, redirects, lists)
- [x] Phase 3 — Evaluator: external process execution + builtins
- [x] Phase 4 — Glob, brace expansion, tilde, $'...', heredoc body, set -e/-x/-u/-o
- [x] Phase 5 — Control flow: if/then/elif/else/fi, for, while, case
- [x] Phase 6 — Functions, local, return
- [x] Phase 7 — Bashisms: [[ ]], arrays (indexed + associative), brace expansion
      — all Phase 5 array tests (see tests/phase5.sh) now passing
- [~] Phase 8 — Line editor + REPL UX. Done: cursor movement incl. word motion,
      editing keys, Home/End, Ctrl-A/E/B/F/U/K/W/L/C/D, history up/down with
      ~/.bash_history persistence + HISTSIZE capping, reverse-i-search (Ctrl-R),
      tab completion for commands + filenames + variables (`$VAR`/`${VAR`),
      `history` builtin (`-c`, `history N`), and multi-line continuation
      (compound commands, unterminated quotes, backslash-newline) driven by the
      parser/lexer `Incomplete` flag. NEEDS interactive TTY testing for the
      ReadKey paths (this dev sandbox is non-TTY; redirected-input paths verified).
      Still deferred: `$(...)`/path-aware completion, completion menus, multi-line
      *re-editing* of a recalled block, `HISTFILESIZE`/timestamps.
- [~] Phase 9 — Script/shell invocation: `bash script.sh`, `bash -c`,
      `-l`/`--login`, `--norc`/`--noprofile`/`--rcfile` flags, startup-file
      sourcing, PS1/PS2/PROMPT_COMMAND, BASH_VERSION, and positional parameters
      ($0, $1.., $#, $@, $* incl. `"$@"`/`"$*"` field-splitting) all work.
      Shebang dispatch: running a `#!` script as a command (`./foo.sh`) reads the
      interpreter and runs it — in-process for bash/sh (child shell: inherits
      exported vars, isolated, `exit` ends only the script), spawning otherwise
      (`/usr/bin/env X` → X via PATH); a `.sh` file with no shebang also runs
      in-process. Still pending: command-substitution in prompts ($(...)).
- [~] Phase 10 — Traps & job control. Done: `trap` (EXIT + INT fire; reset `-`,
      ignore `''`, `-p`, `-l`; other sigspecs stored but never triggered),
      background `&` (thread-based jobs), `jobs`, `wait [%n]`, `fg` (= wait, no
      true terminal hand-off), `bg` (reports unsupported). `DEBUG`/`ERR`/`RETURN` traps
      BUILT since (rev 217). Deferred: `kill %n`, Ctrl+Z suspend, real fg/bg (need fork / SIGTSTP /
      process groups). In-process jobs share env+console with the foreground —
      safe for external commands, races on internal state (documented).

## Signal handling
- SIGINT (Ctrl+C) while a command runs sets `Evaluator._interrupted` from the REPL's
  `Console.CancelKeyPress` handler (e.Cancel=true so the shell survives); loop/command
  boundaries (`ExecScript`/`ExecFor`/`ExecWhile`) and `sleep` poll `CheckInterrupt()`
  and throw `InterruptException` (exit 130). External children get the console's
  CTRL_C_EVENT directly. During line editing the editor sets `TreatControlCAsInput`,
  so Ctrl+C is a key (clear-line) there. Only the interactive REPL registers the
  handler — scripts/-c keep default terminate-on-Ctrl+C. NEEDS interactive testing.
- An INT trap (`trap '…' INT`), if set, runs in `CheckInterrupt()` instead of
  aborting; `trap '' INT` ignores Ctrl+C. EXIT trap runs once at every shell-exit
  path (`Evaluator.RunExitTrap`).
- Ctrl+Z (suspend): still not implemented (no SIGTSTP on Windows).

## Performance / throughput
- **Primary harness: `tools/bench.csx`** (run with `dotnet-script`, already installed).
  References Release `Bash.dll` in-process (no process/JIT noise), best-of-6, reports
  **ns/iter AND bytes/iter** (`GC.GetTotalAllocatedBytes`) + gen0/1/2 counts. The
  authoritative measure for any perf A/B. **Always pass `--no-cache`** when A/B-ing
  after a rebuild — dotnet-script caches compiled scripts and will otherwise serve a
  stale DLL binding (this silently faked a "no change" result once).
- Coarse process-level numbers (`tests/bench/*.sh` via `Measure-Command`) include
  startup/JIT; fine for rough wall-clock, not for A/B of small changes.
- **The interpreter is allocation-bound** — no single CPU hot spot; gen0 GC is cheap so
  not GC-bound either. A `dotnet-trace` cpu-sampling profile MISLED here (only ~2.7k
  samples; its own EventPipe machinery polluted stacks, falsely showing 87% in
  `List.AddRange/CopyTo`); a controlled bench.csx A/B disproved it. Lesson: trust the
  in-process A/B, treat dotnet-trace as a hint.
- **Done (2026-06-14), cumulative loop ~711 → 356 ns/iter (≈50%), 1940 → 1100 B/iter:**
  (a) ExpandToFields single-literal fast-path (EtoF literal 232→64 B); (b) single bare
  `$var`/`${simple}` fast-path under default IFS with no split/glob/brace needed
  (EtoF $i 256→64 B; func.sh 1115→922 ns); (c) ArithParser rewritten to inline
  precedence methods (no `Func<long>` delegates/params arrays, substring-free numbers)
  — arith-eval 384→224 B; this also FIXED two real bugs: `$((1&&1))`/`$((1||0))` used
  to crash and `$((0xff))` returned 0. Marginal Add-vs-AddRange tweak kept.
- Residual: arith ~224 B/eval is now `ExpandVarsInArith`'s StringBuilder; loop ~1100 B
  is mostly per-command dispatch (args/tempAssign lists, scopes).
- **Next levers (measured):** (1) per-command allocation in ExecSimpleCommand
  (`args`/`tempAssign` lists allocated even when empty); (2) skip ExpandVarsInArith's
  StringBuilder when the expr has no identifier needing substitution;
  (3) exception-based break/continue in tight loops. Diminishing returns from here.
- **Re-measured 2026-09-04 (rev 47, `dist/Bash.exe` vs Git for Windows 2.28 bash, wall clock
  best of 3, seconds):** loop 0.56 vs 1.48 · arith 0.71 vs 2.07 · func 0.61 vs 2.30 ·
  loop_big (2 M iters) 1.67 vs 14.90 · startup `-c 'echo hi'` 0.083 vs 0.029 (the .NET runtime
  start; Git Bash wins) · 300× `$(basename) $(dirname) $(echo|wc)` 0.17 vs 20.28 (900 spawns
  in Git Bash) · 5× `grep|sed|sort|uniq|awk` over 50 k lines 0.50 vs 0.35 (native C tools beat
  the managed ones per line) · 3× `find … | wc -l` over the repo 0.13 vs 0.21. Outputs
  byte-identical in all three coreutil scripts. In-process harness (`bench.csx --no-cache`):
  loop 489 ns/it 1092 B/it, arith 757 ns 1435 B, func 1303 ns 3817 B. **Caveat:** the loop
  ns/it is above the 356 recorded on 2026-06-14 with the SAME bytes/it, while the coarse
  process-level loop rate is *higher* than June's (359 K vs 303 K iters/s) — so it is not
  established that anything regressed; an A/B removing the two per-node additions of P4
  (`<( )` mark/release, ERR-trap check) moved nothing outside the ±3 % noise band. Treat the
  in-process numbers as comparable only within one session on one machine state.
  **Correction, same day (the architect: same machine):** bisected by building hg revisions in a
  scratch clone and running the same harness — rev 38 (June's code) measures **358 ns/it today**,
  so the June figure reproduces and the +37 % is real: **P1 (rev 39) 454 ns · P2 (rev 41) 472 ·
  P3+P4 (rev 42+) ~490**, bytes/it 1116 → 1092 (less allocation, more CPU). Three guesses were
  A/B'd and were NOT it: the per-node `<( )` mark/release, the ERR-trap check, and
  `ShellEnvironment.Get`'s special-parameter switch + `int.TryParse` on every lookup (a fast path
  for lower-case names moved nothing; reverted, as did a lazy `BASH_COREUTILS` lookup and `Set`'s
  attribute checks). The P1 diff (language core: `ExecSimpleCommand`, `test`/`[` parser, word
  expander rewrite) is where the remaining ~100 ns lives — NOT yet attributed; next step is
  A/B-ing those three inside rev 39 with `bench.csx --no-cache`, the way the June work was done.
- **Attributed and mostly recovered, same day (rev 50; DECISIONS entry of that date):** a per-node
  harness (`tools/attrib.csx`) split the iteration against the June build. Two of the three were
  real and cheap to fix: the `[` builtin's parser object + argument-list copy (now the POSIX
  1/2/3-argument forms are answered directly: 191 -> 146 ns, 800 -> 544 B) and a `RedirectScope`
  allocated for every simple command with no redirects (74 -> 64 ns, 368 -> 232 B). **Loop now
  ~430 ns/it, 836 B/it** (June 358/1116; before the pass 489/1092; a marginal ~10 ns of that is a
  lower-case fast path in `ShellEnvironment.Get`, A/B-measured); arith ~720, func ~1180. The
  remaining ~65 ns is attributed and left: ~27 in arithmetic identifier resolution through
  `IArithVars` (the P1 redesign that makes `x=y+1` values correct; lever = the parsed-expression
  cache under "Next levers"), ~10 per-node bookkeeping, ~12 in bare-`$i` expansion.

## In-process coreutils (spawn-cost reduction)
On Windows a `CreateProcess` for a foreign exe is a ~10ms floor (no fork; AV scanning
adds variable ms) — see DECISIONS 2026-06-14. The real lever is to NOT spawn: implement
hot, simple, *shell-adjacent* utilities in-process. Boundary deliberately bash-leaning
(things bash syntax half-covers), NOT a full busybox.
- Frequency evidence (all biased, but convergent on the simple hot set): NL2Bash
  (find/xargs/grep — how-to-question bias), the command-line-customization study
  (git/ls/cd/grep — interactive), PaSh pipelines (cat/grep/sed/awk/sort/cut/tr/head/tail).
Target = the classic AT&T System V command set, run through complexity tests:
(1) self-contained (no uid/gid/mode/signal/tty/fifo/device/fork dependency);
(2) bounded (no embedded regex engine or scripting language → else "large");
(3) byte-faithful I/O where it matters (⬡); (4) destructive-safe (⚠).

**Current state (2026-09-04, after P3+P4 — supersedes the wave-by-wave history that stood here;
the old classification is preserved in DECISIONS 2026-06-14 and hg history):**
- **Every tool parses options strictly** (`Opts.Parse`, `Evaluator/Opts.cs`) and follows
  DECISIONS 2026-09-04 #2: an unimplemented option or construct is reported, then the command is
  re-run through a PATH external of the same name if one resolves, else exit 2 —
  `BASH_COREUTILS=auto|builtin|external` overrides. Nothing is silently ignored any more.
- **Text (`Builtins.Text.cs`):** `cat head tail wc rev tac tr cut uniq nl fold paste comm seq
  split od sort tee base64 md5sum sha1sum sha256sum sha512sum hexdump` — GNU flag sets (`head -c`,
  `tail -f`, `sort -k/-n/-V/-h/-u/-s/-o`, `wc` widths, `cut -d/-f/-c/-b/--complement`, …).
- **Files (`Builtins.Files.cs`):** `basename dirname mkdir rmdir touch rm mv cp ls du cmp stat
  mktemp realpath readlink chmod ln truncate` — `ls -l` family is in (decision 5 superseded the
  no-`-l` scoping; mode string is synthesized: `-rw-r--r--`, read-only attribute honored),
  `chmod` maps `-w`/`+w` to the read-only attribute and is loud for everything else, `ln` makes
  hard links and symlinks (symlinks need Developer Mode or elevation).
- **Find / diff / xargs (`Builtins.Find.cs`):** a real `find` expression engine (`-name -iname
  -path -regex -type -maxdepth -mindepth -depth -newer -newermt -mtime -mmin -size -empty -prune
  -quit -print0 -ls -printf -delete -exec ;/+`), `diff` (normal/unified with context, `-r`,
  `-q`, `-s`, `-i -w -b -B -N -a -x`, binary detection, GNU hunk ordering), `xargs` (`-0 -n -I
  -L -r -t -d -a -P -s -E`, GNU exit codes).
- **Search (`Builtins.Search.cs`):** `grep` (all major flags incl. `-A/-B/-C` separators, `-o`,
  `-m`, `-r` with include/exclude, `-z`, `-b`, `-P` via .NET) and a full `sed` compiler/runtime
  (addresses, ranges incl. `+N`/`~N`, `!`, `{ }`, every common command, hold space, `s` flags,
  `-i[SUFFIX]`, `-s`, `-z`). BRE default, `-E`/`-r` ERE (`BreToNet`/`EreToNet`).
- **System (`Builtins.Sys.cs`):** `date` (full `strftime` flags, `-d` via `GnuDate` — ISO/RFC/
  month-name/`@epoch`/times/zones/relative items/weekdays — `-r -u -I -R -f`), `uname` (MSYS
  style: `MINGW64_NT-10.0-19045 … x86_64 Msys`), `hostname`, `arch`, `nproc`, `tty`, `whoami`,
  `id`, `printenv`, `timeout` (kills an external child on expiry; an in-process command is
  interrupted and reported as 124 / 143 with `--preserve-status`), `df` (2026-10-08: Windows
  volumes in GNU's format, `C:` / `//host/share` sources, `C:/` mount points; `-h -H -k -B -P -T
  -t -x -l --total --output`; inode options loud; checked by `tests/df/compare-wsl.sh`).
- **awk (`Builtins.Awk.cs`):** the DECISIONS 2026-09-04 #7 subset — 132 representative one-liners
  are byte-identical to gawk (`tests/cases/awk.sh`); outside the subset the tool is loud (or falls
  through to a PATH awk). gawk-verified deviations from POSIX kept on purpose: `substr` truncates
  positions and clamps a start below 1 without shortening the length; a single-character `FS` is
  literal even if it is a regex metacharacter; integral numbers print as integers at any
  magnitude. Extended 2026-10-10 (rev 193, DECISIONS "SUBSET EXTENDED: awk user functions …"):
  user functions, `print`/`printf > file` / `>> file`, `getline [var] < file`, `close`, `fflush`,
  3-argument `match`, `--version`; checked against gawk 5.1 by `tests/cases/awk_extended.sh`.
  Recursion stops with a fatal error at about 900 calls deep on AOT (300 on JIT), never a crash.
- **Processes (`Builtins.Proc.cs`, ratified 2026-09-04):** `pgrep pkill ps` — Toolhelp32 list plus
  `NtQueryInformationProcess` command lines; `-f -x -l -a -c -n -o -v -P -d`, signals accepted
  (all forceful), `ps -e/-ef/aux/-p/-o pid,ppid,comm,args`. Names match case-insensitively; the
  shell excludes itself and `pkill` refuses aloud both its ancestors (ppid chain) and any process
  whose command line carries the pkill invocation itself (ppid chains break at MSYS `exec`
  boundaries — measured under Claude Code). awk's `print > "/dev/stderr"` and `"/dev/stdout"`
  were admitted at the same time.
- **Still in `Builtins.cs`:** `factor cal expr which hash kill trap jobs fg bg history exec`.
- **PATH:** the inherited one, the shell's own directory first, and `$PATH` assignments are mirrored into the process environment that command
  lookup reads. `Path` (Windows spelling) is imported as `PATH`.
- **Quoted-glob bug FIXED (2026-06-14):** `echo '*'` / `echo "*.cs"` / `echo '{a,b}'`
  used to glob/brace-expand (ExpandToFields applied them to ALL fields, losing quotedness).
  Now each field tracks an *unquoted*-metachar flag (`fieldGlob`); brace/glob apply only
  to those. Quoted stays literal; unquoted `*`/`{a,b}` still expand. (Found via `expr 2 '*' 4`.)
- **Redirect fixes (2026-06-14):** `/dev/null` (+ `/dev/stdout`/`/dev/stderr`) handled
  in `ApplyRedirects` (was crashing — became `F:\dev\null`); output redirects are now
  **fd-aware** for builtins (`2>file` → stderr, not stdout); a failed redirect (or other
  runtime `EvalException` like div-by-zero) now fails just that command and the
  list/script continues (via `RunStatement`), matching bash.
- **External-command redirect rewrite (2026-06-14):** `ApplyRedirects` (a `Console`
  TextWriter swap) cannot reach a child process's OS handles, and `ExecSimpleCommand`
  ran it *unconditionally* before `ExecExternal` re-opened the same files — so external
  `>file` threw a **sharing violation that crashed the shell**, and external
  `2>file`/`2>/dev/null`/`</dev/null` were silently ignored. Fix: redirects now apply
  in exactly ONE place per command type — builtins/functions take the `Console` swap
  (`ExecSimpleCommand` gates on `Builtins.Has(name) || _functions`), and `ExecExternal`
  owns a self-contained fd-map for externals: stdin/stdout/stderr each to file (trunc/
  append), `/dev/null` (→`Stream.Null`), `/dev/stdout`·`/dev/stderr`, `2>&1`/`1>&2`, and
  pipeline handles. Guarded by `cases/redirect_ext.sh`. See DECISIONS 2026-06-14.
- **Builtin `2>&1` FIXED (2026-06-14):** `2>&1` parses as `OutputDup`(fd 2, target "1"),
  but `ApplyRedirects` only handled it under a never-matching `InputDup` case, so builtin
  stderr→stdout merging silently did nothing (`$(cat missing 2>&1)` captured ""). Now both
  dup directions are `OutputDup` cases keyed on fd; `cmd >/dev/null 2>&1` suppresses both.
  Covered by `cases/redirect.sh`.

## Pipeline & output fidelity (both fixed 2026-06-14)
- **Multi-stage builtin pipeline race — FIXED.** All-in-process pipelines (every stage a
  builtin/function/assignment, per `AllStagesInProcess`) now run **sequentially with
  buffering** via `ExecPipelineSequential` (each stage's captured stdout feeds the next
  through `ExecuteWithStdin`) — no concurrent threads, so no Console-global race.
  Pipelines containing an external still use `ExecPipelineViaThreads`. Guarded by
  `tests/cases/pipeline.sh` (3- and 4-stage all-builtin). Caveat: sequential stages
  buffer in memory (fine for typical sizes) and are text (a binary mid-pipe loses
  byte-fidelity — rare); a mixed pipeline with a builtin *between* two externals can
  still race on Console (uncommon; revisit if hit).
- **CRLF output — FIXED.** `NewLine = "\n"` set on Console.Out/Error at startup and on
  every installed StreamWriter (redirects, pipe stages) + capture StringWriters. So
  `echo hi | wc -c` = 3 and redirected text is LF. (cat's raw byte path was already
  faithful.)
  - Byte-faithful I/O: `CurrentRawStdout()` returns the raw byte sink (file-redirect
    FileStream via `_rawStdout`, else pipeline `_pipeStdout`, else
    `Console.OpenStandardOutput`), or null when `$(...)`-captured (`_capturing`) →
    caller writes text. `RedirectScope` saves/restores `_rawStdout`; capture sites
    set `_capturing`. cat is byte-faithful for file args (verified: binary copy
    cmp-identical); stdin path is text for now.
- Wave 3 (⚠ destructive): `rm`, `mv`, `cp`.
- Wave 4 (moderate): `ls`(scoped), `sort`, `find`, `xargs`, `expr`, `date`, `du`, `split`,
  `od`, `diff`, `uname`, `hostname`, `kill`, `cal`, `factor`; + PATH `hash` cache.
- Wave 5 (large, optional): `grep`, then `sed`, then `awk`, `bc`.

## Open Questions
- General Unix root mapping (`/usr`, `/etc`) stays deferred — see DECISIONS.md. Drive-letter
  (`/c/…`) and `/tmp` mapping are done (DECISIONS 2026-09-04 #4).
- (Resolved 2026-09-04) Decision 3 spike: Claude Code's cwd read-back accepts the native
  `F:\…` form that `pwd -P` prints — verified with a nested `claude -p` session using
  `CLAUDE_CODE_GIT_BASH_PATH=…\Bash.exe`; `cd sub` in one call was still in effect in the next.

## Test Assets
- **`tests/run-tests.sh [--no-build] [--detached] [--interpreter <exe>]`** (PowerShell runner removed at hg 826; 338 cases on
  2026-11-24, 6 of them aot-only). `--detached` starts every case as Claude Code starts its shell: DETACHED_PROCESS, no
  console, stdin NUL, stdout to a file. That is the only way to exercise the console-less spawn
  path; a run from a console cannot reach it. `--interpreter` tests a given exe, such as the AOT
  publish or `dist/`. The runner prints the interpreter and build it tested. A case registered
  `aot-only` in tests/cases.tsv (icu_lazy, 2026-10-18; five lone-copy cases since) runs only on the Native AOT build (no `Bash.dll` beside the
  exe) and is reported "SKIP" on a line of its own otherwise; tools/deploy.sh runs the suite on the AOT build.
  Self-checking runner. Builds Release, runs each
  script-mode test, compares STDOUT (stderr discarded) line-by-line against
  `tests/expected/<name>.out`, prints PASS/FAIL, exits non-zero on any failure.
  `--no-build` skips the build. Expected files are authored from bash semantics
  (not captured blindly): for `awk`/`procsub`/`sysutils2` (P4) they were generated by
  running the same script under Git Bash/gawk, diffed against C#Bash, and only the
  by-design lines (the loud boundary) kept from C#Bash's output. The cases and why each exists: the
  table in tests/cases.tsv (one line each). `parser2` guards the
  2026-09-05 defect report (nested `$( )` inside `$(( ))`, backslash-newline continuation,
  quoted `$(cmd arg)`, `echo -e`/`printf`).
  `flags.sh` and `procsub.sh` invoke the interpreter recursively through
  `$BASH`. `tests/fixtures/awk/` holds the small input files the awk/procsub cases read.
  A test line whose producer writes two lines into `| head -1` is racy (141 vs the real
  status) in bash too — capture with `$( )` first, as `sysutils2.sh` does.
- **`tests/compat/run-compat.sh`** — the Claude Code compatibility battery: runs every probe
  in `tests/compat/probes.txt` (probes separated by `----` lines; APPEND only — numbers are
  positional) through a reference bash and through C#Bash in identical fresh fixture dirs, and
  passes a probe only when stdout + exit code are byte-identical. `baseline.txt` is the ratchet:
  any listed probe that stops passing fails the run; newly passing probes are reported and
  folded in with `--update-baseline`. Reference bash: WSL's GNU bash (`wsl.exe -e bash`, each probe
  started in its fixture directory, seen as `/mnt/<drive>/...`) since 2026-10-19, or `--reference <bash>`.
  It is RUN to identify it, and C#Bash (any build) is refused (2026-10-12: with
  `CLAUDE_CODE_GIT_BASH_PATH` naming the deployed C#Bash the battery had compared C#Bash with itself).
  Until 2026-10-19 the reference was Git for Windows' bash, found through `git.exe` on PATH, and WSL was
  refused as a different OS; the move rebuilt the baseline (DECISIONS 2026-10-19 "the battery's reference").
  `--update-baseline` writes it (LF; the PowerShell runner, gone at hg 826, wrote CRLF).
- **`tests/corpus/run-n.sh`** (in WSL's bash: `wsl.exe -e bash tests/corpus/run-n.sh`) — the `-n` corpus: C#Bash's `bash -n` verdict against GNU's
  on WSL's 912 bash-completion scripts (fetched each run into `tests/corpus/files`, ignored: third-party
  files are not committed). `manifest.txt` pins each file's sha256 and GNU's verdict (drift stops the run,
  exit 2); `baseline.txt` is the ratchet (844 at rev 230; a lost agreement is exit 1). Builds Release
  first unless `--no-build` / `--cs`.
- **`tests/bench/compare3.sh --build`** — the benchmark of the committed tree: refuses a dirty tree,
  publishes AOT with `tools/publish-aot.cmd` to `tests/bench/aot` (ignored), checks the stamp, and times
  it against `dist/Bash.exe` in alternating rounds (columns `deployed` and `change`).
- **The compat battery** (`tests/compat/run-compat.sh`, probes.txt, baseline.txt; `work/` is scratch, ignored): seeded
  2026-09-04 at 86/228; 217/228 after P4; 237 probes, 217 pass (2026-11-07). Probe 172 (`export -p | grep -c PATH`) is deliberately NOT in
  the baseline: its count depends on the launching environment (Git Bash adds `ORIGINAL_PATH`).
  **Probe authoring (web-d6's observation, 2026-09-08):** a parse-time defect is invisible to a
  probe that lives in the same file as the construct it tests — the whole probe dies before
  its first line runs and every other construct in it reports nothing. When a probe carries
  several constructs, or tests one suspected of failing to parse, wrap the risky one in
  `eval '…'` so the failure is confined to that construct and the rest still report. Probe 235
  (lone `$`) is the kind that would have hidden the sed and UNC results had they shared a probe.
- `tests/cases/*.sh` — runner-owned scripts; `tests/expected/*.out` — expected stdout.
- **`tests/MANUAL.md`** — checklist for interactive/TTY-only features (line editor,
  history, Ctrl+R, completion, PS2 continuation, prompt, Ctrl+C/traps, jobs) that
  can't be scripted. Walk it in a real terminal.
- `tests/phase5.sh` — array + associative-array coverage (single index, append,
  `"${arr[@]}"` field splitting, `${!arr[@]}` keys, `unset arr[n]`, assoc
  iterate, arithmetic index). All passing as of 2026-06-13.
- `tests/gap.sh` — empty/undeclared array → zero fields, quoted `""` → one field,
  unquoted unset → zero fields, single-quote no-split, mid-word `@` join.
- `tests/quote.sh` — single-quoted word-splitting guard.
- `tests/cont.in` — backslash-newline continuation input (pipe via stdin).
- `tests/test.bashrc` + `tests/repl.in` — startup-file sourcing, PS1/PROMPT_COMMAND
  exercised via `--rcfile … < repl.in`.
- `tests/args.sh` — positional parameters ($0/$1/$#/$@ incl. `for x in "$@"`),
  run as `args.sh apple banana cherry`.
- `tests/bench/{loop,arith,func,loop_big}.sh` — interpreter throughput; `coreutils.sh` (900
  coreutil calls: the spawn-cost case), `pipeline.sh` (grep|sed|sort|uniq|awk over 50 k lines,
  generated in `$TEMP`), `find.sh` (walk this repo) — added 2026-09-04. **`compare.sh`** runs every
  one under a reference bash and C#Bash (best of N, ratio, startup, output agreement); run it from
  Git Bash: `tests/bench/compare.sh [Bash.exe] [reference bash] [rounds]`. Wall clock includes
  startup; per-iteration A/Bs belong to `tools/bench.csx --no-cache`.

## Out of Scope
- Full bash 5.x fidelity (coproc, output process substitution `>( )`, etc.; input `<( )` works)
- Real job control with terminal hand-off / Ctrl+Z suspend (no fork/SIGTSTP on
  Windows). Basic background `&`/`jobs`/`wait` ARE implemented (Phase 10).
