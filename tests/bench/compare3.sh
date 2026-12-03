#!/usr/bin/env bash
# Three-way wall-clock comparison: C#Bash vs Git for Windows bash vs WSL bash.
#
#   tests/bench/compare3.sh              the deployed build (dist/Bash.exe)        (run it FROM Git Bash)
#   tests/bench/compare3.sh --build      the committed working tree, published AOT here, against
#                                        the deployed build: THE way to measure an undeployed rev
#   tests/bench/compare3.sh --cs <exe>   some other existing build
#
# Run it from the repository root through Git's bin/bash.exe redirect, the program it times as Git Bash:
#   F:/Tools/PortableGit/bin/bash.exe tests/bench/compare3.sh --build
# How it is started no longer changes the result: no LANG or LC_* reaches a timed shell (see below).
#
# THIS IS THE BENCHMARK, and it runs one way (frozen 2026-10-06, DECISIONS.md "The benchmark is
# one fixed command"). The method lives here, not in the caller:
#   * every launch is made and timed by tools/benchtimer: CreateProcessW straight to the shell (the
#     way Claude Code launches one) on the high-resolution clock. Never bash's `time` inside Git
#     Bash: that made Git Bash the launcher, which added ~30 ms to every NATIVE launch (C#Bash, WSL)
#     but not to Git Bash launching itself (fixed 2026-10-06);
#   * each row runs the SAME script in each shell: C#Bash best of 9, Git Bash and WSL best of 3;
#   * startup is the MEDIAN of 5 samples, each the total of 100 consecutive `-c 'exit 0'` launches
#     divided by 100, for all three shells (a minimum of single launches on a 1 ms clock invented a
#     "+1 ms" on 2026-10-06; ONE such sample moves by ~1.5 ms between runs and invented a "+1.2 ms
#     regression" on 2026-10-10, so the architect ratified the median of 5 that day);
#   * the outputs are compared, so a fast wrong answer cannot look like a win;
#   * the machine's BASELINE is timed before the rows and after them (2026-11-08, DECISIONS "baselines"): a sieve
#     (benchtimer --sieve) and a fixed small Windows program launched as the startup row launches a shell; neither is
#     a shell being compared, so the table says how fast the machine was while it ran;
#   * every run prints its build stamp, date and method and appends its table to results.md here.
# The options choose WHICH build, never how it is timed: --build (2026-10-12) publishes the committed
# tree with tools/publish-aot.cmd into tests/bench/aot (a dirty tree is refused; the stamp must name the
# revision) and times it against dist/Bash.exe in alternating rounds, adding "deployed" and "change"
# columns; --cs times a build someone already has. A build made by hand into a scratch directory is
# not the benchmark. Changing the method is an explicit decision recorded in DECISIONS.md, never an
# argument.
#
# Times are wall clock and include process startup, which is the number a user actually pays.
#
# Fairness notes, because the three are not interchangeable:
#  * WSL is reached through `wsl.exe -e bash -c` (System32\bash.exe only as a fallback), so its scripts are sourced
#    into one WSL bash; the other two run the script directly. One shell process either way.
#  * WSL sees this repository through /mnt/<drive>, a 9P filesystem — that is a real cost of
#    using WSL bash on Windows files, so it is reported rather than engineered away, and the
#    filesystem-touching rows are marked.
#  * WSL bash is native Linux bash; Git Bash is bash on the MSYS2 POSIX emulation layer.
#  * MSYS2_ARG_CONV_EXCL is set for every WSL call: Git Bash rewrites a /mnt/... value it passes to
#    a native program, which silently pointed a benchmark at the wrong directory and timed the
#    resulting failure (caught 2026-09-13).
#  * pipeline.sh writes its input to $TMPDIR, which for WSL is ext4 INSIDE the VM and for the other
#    two is the Windows temp directory — so that row gives WSL a filesystem advantage as well as a
#    tool-speed one.
#  * No locale reaches a shell from here (2026-10-18, the architect: time Git Bash the way Claude Code runs it).
#    Claude Code runs each call as `bash.exe -c "<wrapper>"`, not a login shell, and its snapshot carries PATH but
#    not LANG, so Git Bash's GNU tools work byte-wise in the C locale, as C#Bash's do. The login Git Bash this
#    script was started from until 2026-10-19 had LANG=en_US.UTF-8 (/etc/profile.d/lang.sh), which made Git
#    Bash's pipeline row 11-22 % slower (DECISIONS 2026-10-18 "CORRECTION to …"); a non-login start had none,
#    so the row depended on how the script was started.
set -u
unset LANG LC_ALL LC_CTYPE LC_COLLATE LC_MESSAGES LC_MONETARY LC_NUMERIC LC_TIME
# The HOST (the shell running this script) is named in every table (2026-11-08, the architect: "calibrate the deltas
# between running the benchmarks with C#Bash and Git Bash", before Git Bash is retired). Every launch is made and timed
# by tools/benchtimer, so a host differs only in the environment the timed shells inherit. It refused C#Bash until then,
# a rule from before the timer (2026-10-06), when the harness's own `time` was the host's.
host="${BASH_VERSION:-?}"
# `pwd -P`: the folder as this host names it, whatever PWD it inherited. Git Bash 5.3 takes over an inherited PWD, and
# C#Bash hands its own (`F:/x`), so `pwd` gave F:/... and to_wsl made /mntF:/... (2026-11-07: every WSL row failed)
here="$(cd "$(dirname "$0")" && pwd -P)"
root="$(cd "$here/../.." && pwd)"

CS_ROUNDS=9          # C#Bash: best of 9
OTHER_ROUNDS=3       # Git Bash, WSL: best of 3
STARTUP_N=100        # startup: total of 100 launches / 100 is one sample ...
STARTUP_SAMPLES=5    # ... and the row is the median of 5 samples (2026-10-10)
SIEVE_ROUNDS=9       # the baseline's sieve: best of 9 (and their mean)
LAUNCH_EXE=C:/Windows/System32/HOSTNAME.EXE   # the baseline's launch: fixed, small, exits 0, reads nothing
SIEVE_REF=0.0310     # quiet references in seconds: the medians of 4 quiet measurements in the window of 2026-11-08
LAUNCH_REF=0.0076    # 07:24-07:33, all 12 sessions holding (sieve best 0.0300-0.0313, launch 0.0075-0.0080)

usage() { echo "usage: tests/bench/compare3.sh [--build | --cs <exe>]   (the method is fixed; see the header)" >&2; exit 2; }

cs="$root/dist/Bash.exe"; cs_from="dist (deployed)"
build=0
while [ $# -gt 0 ]; do
  case "$1" in
    --cs)    [ $# -ge 2 ] && [ $build = 0 ] || usage; cs="$2"; cs_from="--cs (NOT the deployed build)"; shift 2 ;;
    --build) [ "$cs_from" = "dist (deployed)" ] || usage; build=1; shift ;;
    *) usage ;;
  esac
done

# ── --build: the committed working tree, published as shipped, timed against the deployed build ──
# (2026-10-12, the architect: "repetitive tools here need to be contracts, period"). The build under
# test was made by hand before, into scratch directories; now it is made here, one way: the tree must
# be clean (the stamp names a revision), tools/publish-aot.cmd publishes it to tests/bench/aot (ignored),
# and its stamp must carry the tree's node. Each C#Bash row then times the build and the deployed
# build in alternating rounds, so drift on the machine falls on both alike (Git Bash moved 1-2% between
# two back-to-back runs on 2026-10-12, as large as the differences being read).
deployed=""
if [ $build = 1 ]; then
  command -v hg >/dev/null || { echo "compare3 --build: hg is not on PATH" >&2; exit 2; }
  dirty=$(cd "$root" && hg status -mard) || { echo "compare3 --build: hg status failed" >&2; exit 2; }
  [ -z "$dirty" ] || { printf 'compare3 --build: the working tree has uncommitted changes; commit first (the stamp must name a revision):\n%s\n' "$dirty" >&2; exit 2; }
  node=$(cd "$root" && hg id -i); rev=$(cd "$root" && hg id -n)
  aot="$here/aot"
  echo "compare3 --build: publishing rev $rev ($node) with tools/publish-aot.cmd to $aot (log: $here/aot.log)" >&2
  MSYS2_ARG_CONV_EXCL='*' cmd.exe /c "$(cygpath -w "$root/tools/publish-aot.cmd")" "$(cygpath -w "$aot")" > "$here/aot.log" 2>&1 \
    || { echo "compare3 --build: the publish FAILED; the end of $here/aot.log:" >&2; tail -5 "$here/aot.log" >&2; exit 2; }
  "$aot/Bash.exe" --version 2>/dev/null | grep -q "hg\.$node $rev\$" \
    || { echo "compare3 --build: $aot/Bash.exe does not carry the stamp of rev $rev ($node)" >&2; exit 2; }
  deployed="$cs"; cs="$aot/Bash.exe"; cs_from="--build: rev $rev, NOT deployed"
  [ -x "$deployed" ] || { echo "compare3 --build: no deployed build at $deployed to compare with" >&2; exit 2; }
fi
[ -x "$cs" ] || { echo "compare3: no C#Bash build at $cs" >&2; exit 2; }

# ── the other two shells ─────────────────────────────────────────────────────
# Git Bash is configured, never searched for: Git's bin/bash.exe redirect, the program Claude Code starts when it
# uses Git Bash. The redirect starts usr/bin/bash.exe and costs ~8 ms per start, which every such Claude Code call
# pays. Until 2026-10-19 this was usr/bin/_bash.exe, started directly (README "Benchmark provenance").
# PINNED (2026-11-08, the architect: "The benchmark should not have changed at all"): Git for Windows 2.28.0's
# PortableGit, the Git Bash every table to hg-686 timed, in a folder only this benchmark uses (F:/Tools/PortableGit was
# replaced by a 5.3.15 on 2026-11-07, which changed the column and broke WSL's). Downloaded from Git for Windows' 2.28.0
# release, SHA-256 0cd682188b76eeb3a5da3a466d4095d2ccd892e07aae5871c45bf8c43cdb3b13 as published, unpacked whole.
# Git Bash and WSL are each optional (the architect, 2026-11-09): a missing one leaves its column out with a note; with
# neither, the benchmark is bypassed (nothing timed, nothing appended). Git Bash of any version runs, its version shown
# under the column title; GITBASH_VERSION is the one every earlier table timed, and another is named in a note.
# Its location is benchmark-git-bash in tools/build.config (2026-12-01; until then this line): `none` leaves the column out.
. "$root/tools/build-config.sh"; build_config benchmark-git-bash
GITBASH=$bc_benchmark_git_bash
GITBASH_VERSION="4.4.23(1)-release"
gitbash=""; gitver=""
if [ -z "$GITBASH" ]; then
  echo "compare3: NOTE: no Git Bash (benchmark-git-bash = none in tools/build.config): its column is left out" >&2
elif [ ! -x "$GITBASH" ]; then
  echo "compare3: NOTE: no Git Bash at $GITBASH (benchmark-git-bash in tools/build.config): its column is left out" >&2
else
  gitbash="$GITBASH"
  gitver=$("$GITBASH" -c 'echo "$BASH_VERSION"' 2>/dev/null)
  [ "$gitver" = "$GITBASH_VERSION" ] || echo "compare3: NOTE: Git Bash is bash '$gitver', not $GITBASH_VERSION, the version every earlier table timed: its ratios are not comparable with theirs" >&2
fi

# The launcher and clock. Built from tools/benchtimer, never searched for.
TIMER="$root/tools/benchtimer/bin/benchtimer.exe"
[ -x "$TIMER" ] || { echo "compare3: FATAL: the timer is not built: $TIMER (build: dotnet build tools/benchtimer -c Release -o tools/benchtimer/bin)" >&2; exit 2; }
"$TIMER" --sieve 1 >/dev/null 2>&1 || { echo "compare3: FATAL: the timer has no --sieve: rebuild it (build: dotnet build tools/benchtimer -c Release -o tools/benchtimer/bin)" >&2; exit 2; }
[ -x "$LAUNCH_EXE" ] || { echo "compare3: FATAL: the baseline's launch program is missing: $LAUNCH_EXE" >&2; exit 2; }

# WSL's bash, as a command prefix: `wsl.exe -e bash` first. System32\bash.exe (the legacy
# launcher) ranks first on a default PATH and pre-empts other shells -- including C#Bash under
# Claude Code -- so it may have been moved away; it is only the fallback (2026-10-03).
# Windows' folder, WINDOWS-rooted: best() hands these to benchtimer (.NET) under MSYS2_ARG_CONV_EXCL='*', unconverted,
# and .NET resolves /c/x against the current drive (F:/c/x). Git Bash upper-cases the name (SYSTEMROOT), C#Bash keeps
# Windows' (SystemRoot), so both are read (2026-11-08: under a C#Bash host the /c/WINDOWS fallback failed every WSL row).
winroot="${SYSTEMROOT:-${SystemRoot:-C:/WINDOWS}}"
wslcmd=()
for c in "$winroot/System32/wsl.exe" C:/WINDOWS/System32/wsl.exe; do
  [ -x "$c" ] && wslcmd=("$c" -e bash) && break
done
if [ ${#wslcmd[@]} -eq 0 ]; then
  for c in "$winroot/System32/bash.exe" C:/WINDOWS/System32/bash.exe; do
    [ -x "$c" ] && wslcmd=("$c") && break
  done
fi
if [ ${#wslcmd[@]} -gt 0 ]; then
  "${wslcmd[@]}" -c 'exit 0' >/dev/null 2>&1 || wslcmd=()     # installed but no distro configured
fi
wsl="${wslcmd[*]}"
[ ${#wslcmd[@]} -gt 0 ] || echo "compare3: NOTE: no WSL bash: its column is left out" >&2
if [ -z "$gitbash" ] && [ ${#wslcmd[@]} -eq 0 ]; then
  echo "compare3: !!! BYPASSED: neither Git Bash ($GITBASH) nor WSL's bash is here, so C#Bash has nothing to be compared with; nothing timed, nothing appended to results.md" >&2
  exit 0
fi

# /f/x/y (Git Bash's form) or F:/x/y (C#Bash's)  ->  /mnt/f/x/y
to_wsl() { case $1 in [A-Za-z]:/*) local d=${1:0:1}; printf '/mnt/%s%s' "${d,,}" "${1:2}" ;; *) printf '/mnt%s' "$1" ;; esac; }
# and the path must be there for WSL, before any timing: a wrong one fails every WSL row (2026-11-07)
if [ ${#wslcmd[@]} -gt 0 ] && ! MSYS2_ARG_CONV_EXCL='*' "${wslcmd[@]}" -c "test -f $(to_wsl "$here")/compare3.sh" >/dev/null 2>&1; then
  echo "compare3: FATAL: WSL cannot see this folder as $(to_wsl "$here")" >&2; exit 2
fi

export BENCH_DIR="$here"      # see find.sh: $0 is unusable in a sourced script

# one benchmark in one shell: the best of its rounds, in seconds. The timer prints
# "<min> <total> <n>" and fails (loudly, on stderr) if any launch exits non-zero.
best() {
  local which=$1 script=$2 rounds=$OTHER_ROUNDS out
  [ "$which" = cs ] && rounds=$CS_ROUNDS
  case "$which" in
    cs)   out=$("$TIMER" "$rounds" "$cs" "$script") ;;
    git)  out=$("$TIMER" "$rounds" "$gitbash" "$script") ;;
    # BENCH_DIR is passed explicitly: in a SOURCED script $0 is the shell, not the file, so a
    # benchmark that located itself from $0 built its fixture in /bin and timed the failure.
    wsl)  out=$(MSYS2_ARG_CONV_EXCL='*' "$TIMER" "$rounds" "${wslcmd[@]}" -c "BENCH_DIR=$(to_wsl "$here") . $(to_wsl "$script")") ;;
  esac
  # benchtimer exits 3 when a launch ran past its limit (a hang, killed with its children): the cell says so and the
  # run goes on to the next row (a Git Bash fork hang stalled the whole run 10 h, 2026-11-13)
  case $? in 0) ;; 3) printf 'TIMEOUT'; return ;; *) printf 'FAIL'; return ;; esac
  awk -v t="${out%% *}" 'BEGIN{printf "%.3f", t}'
}

ratio() { awk -v a="$1" -v b="$2" 'BEGIN{ if (a ~ /^[0-9.]+$/ && b ~ /^[0-9.]+$/ && b+0 > 0) printf "%.1fx", a/b; else printf "-" }'; }

# --build: the build and the deployed build in ALTERNATING single launches, best of CS_ROUNDS each,
# so both see the same machine. Prints "<build> <deployed>".
best_pair() {
  local script=$1 r out ta="" tb=""
  for ((r = 0; r < CS_ROUNDS; r++)); do
    out=$("$TIMER" 1 "$cs" "$script") || { printf 'FAIL FAIL'; return; }; ta+="${out%% *}"$'\n'
    out=$("$TIMER" 1 "$deployed" "$script") || { printf 'FAIL FAIL'; return; }; tb+="${out%% *}"$'\n'
  done
  printf '%s %s' "$(printf '%s' "$ta" | sort -g | awk 'NR==1{printf "%.3f", $1}')" "$(printf '%s' "$tb" | sort -g | awk 'NR==1{printf "%.3f", $1}')"
}

# --build: startup for both, samples alternating, each row the median of STARTUP_SAMPLES. "<build> <deployed>".
startup_pair() {
  local k out sa="" sb="" exe
  for exe in "$cs" "$deployed"; do "$exe" -c 'exit 7' >/dev/null 2>&1; [ $? -eq 7 ] || { printf 'FAIL FAIL'; return; }; done
  for ((k = 0; k < STARTUP_SAMPLES; k++)); do
    out=$("$TIMER" "$STARTUP_N" "$cs" -c 'exit 0') || { printf 'FAIL FAIL'; return; }
    sa+=$(awk '{printf "%.6f\n", $2/$3}' <<< "$out")$'\n'
    out=$("$TIMER" "$STARTUP_N" "$deployed" -c 'exit 0') || { printf 'FAIL FAIL'; return; }
    sb+=$(awk '{printf "%.6f\n", $2/$3}' <<< "$out")$'\n'
  done
  printf '%s %s' "$(printf '%s' "$sa" | sort -n | awk '{v[NR]=$1} END{printf "%.4f", v[int((NR+1)/2)]}')" \
                 "$(printf '%s' "$sb" | sort -n | awk '{v[NR]=$1} END{printf "%.4f", v[int((NR+1)/2)]}')"
}

# the build's time against the deployed build's, as a signed percentage
change() { awk -v a="$1" -v b="$2" 'BEGIN{ if (a ~ /^[0-9.]+$/ && b ~ /^[0-9.]+$/ && b+0 > 0) printf "%+.1f%%", (a-b)*100/b; else printf "-" }'; }

# per-launch startup of one shell: the median of STARTUP_SAMPLES samples, each the total of STARTUP_N
# launches / STARTUP_N. Gated on a control that the shell really ran a command (exit 7 comes back as
# 7), so a failing launch cannot time fast.
startup() {
  local out k samples=""
  "$@" -c 'exit 7' >/dev/null 2>&1
  [ $? -eq 7 ] || { printf 'FAIL'; return; }
  for ((k = 0; k < STARTUP_SAMPLES; k++)); do
    out=$("$TIMER" "$STARTUP_N" "$@" -c 'exit 0') || { printf 'FAIL'; return; }
    # fields: <n> <total seconds> <launches>; "$@" is the shell, so no `set --` here
    samples+=$(awk '{printf "%.6f\n", $2/$3}' <<< "$out")$'\n'
  done
  printf '%s' "$samples" | sort -n | awk '{v[NR]=$1} END{printf "%.4f", v[int((NR+1)/2)]}'
}

# the machine's baseline, one line: the sieve (best of SIEVE_ROUNDS, and their mean) and the launch (as startup()
# times a shell), each against its quiet reference when one is set. $1 names the moment (before / after).
baseline() {
  local out k samples="" sv="FAIL" mean="" ln="FAIL"
  if out=$("$TIMER" --sieve "$SIEVE_ROUNDS"); then
    sv=$(awk '{printf "%.4f", $1}' <<< "$out"); mean=$(awk '{printf "%.4f", $2/$3}' <<< "$out")
  fi
  for ((k = 0; k < STARTUP_SAMPLES; k++)); do
    out=$("$TIMER" "$STARTUP_N" "$LAUNCH_EXE") || { samples=""; break; }
    samples+=$(awk '{printf "%.6f\n", $2/$3}' <<< "$out")$'\n'
  done
  [ -n "$samples" ] && ln=$(printf '%s' "$samples" | sort -n | awk '{v[NR]=$1} END{printf "%.4f", v[int((NR+1)/2)]}')
  printf 'baseline : %-6s sieve %s s (mean %s)%s   launch %s s%s\n' "$1" "$sv" "${mean:--}" "$(against "$sv" "$SIEVE_REF")" \
    "$ln" "$(against "$ln" "$LAUNCH_REF")"
}
against() { [ -n "$2" ] && printf ' %s vs quiet %s' "$(change "$1" "$2")" "$2"; }

report() {
  echo "date     : $(date '+%Y-%m-%d %H:%M:%S')"
  echo "host     : bash $host   (the shell running this script)"
  echo "C#Bash   : $cs   [$cs_from]"
  "$cs" --version 2>/dev/null | tail -1 | sed 's/^/           /'
  if [ -n "$deployed" ]; then
    echo "deployed : $deployed   [timed in alternating rounds with the build]"
    "$deployed" --version 2>/dev/null | tail -1 | sed 's/^/           /'
  fi
  echo "Git Bash : ${gitbash:-<none>}"
  [ -n "$gitbash" ] && "$gitbash" -c 'echo "           bash $BASH_VERSION"' 2>/dev/null
  echo "WSL bash : ${wsl:-<none — skipped>}"
  [ -n "$wsl" ] && "${wslcmd[@]}" -c 'echo "           bash $BASH_VERSION on $(uname -sr)"' 2>/dev/null
  echo "method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)"
  echo "           rows = best of $CS_ROUNDS (C#Bash) / best of $OTHER_ROUNDS (Git Bash, WSL); startup = median of $STARTUP_SAMPLES samples, each total of $STARTUP_N launches / $STARTUP_N"
  echo "           no LANG or LC_* passed to any shell (Git Bash as Claude Code runs it: C locale)"
  echo "           baseline = benchtimer --sieve (primes below 10,000,000, one thread), best of $SIEVE_ROUNDS (mean too);"
  echo "           launch = $LAUNCH_EXE ($(wc -c < "$LAUNCH_EXE" | tr -d ' ') bytes) timed as startup is"
  baseline before
  echo

  if [ -n "$deployed" ]; then
    printf '%-11s %10s %10s %8s %10s %10s   %8s %8s\n' benchmark 'build' 'deployed' 'change' 'Git Bash' 'WSL' 'vs Git' 'vs WSL'
    printf '%-11s %10s %10s %8s %10s\n' '' '' '' '' "${gitver:+${gitver%-release}}"   # the Git Bash version, under its title
    printf -- '----------------------------------------------------------------------------------------\n'
  else
    printf '%-11s %10s %10s %10s   %8s %8s\n' benchmark 'C#Bash' 'Git Bash' 'WSL' 'vs Git' 'vs WSL'
    printf '%-11s %10s %10s\n' '' '' "${gitver:+${gitver%-release}}"   # the Git Bash version, under its title
    printf -- '----------------------------------------------------------------------\n'
  fi

  local b s c d g w mark pair
  for b in loop arith func loop_big strings coreutils pipeline find; do
    s="$here/$b.sh"
    [ -f "$s" ] || continue
    if [ -n "$deployed" ]; then pair=$(best_pair "$s"); c=${pair% *}; d=${pair#* }; else c=$(best cs "$s"); fi
    g=""; [ -n "$gitbash" ] && g=$(best git "$s")
    w=""; [ -n "$wsl" ] && w=$(best wsl "$s")
    mark=""
    case "$b" in pipeline|find|coreutils) mark=" *" ;; esac
    if [ -n "$deployed" ]; then
      printf '%-11s %10s %10s %8s %10s %10s   %8s %8s%s\n' "$b" "$c" "$d" "$(change "$c" "$d")" "${g:--}" "${w:--}" \
        "$( [ -n "$g" ] && ratio "$g" "$c" || echo - )" \
        "$( [ -n "$w" ] && ratio "$w" "$c" || echo - )" "$mark"
    else
      printf '%-11s %10s %10s %10s   %8s %8s%s\n' "$b" "$c" "${g:--}" "${w:--}" \
        "$( [ -n "$g" ] && ratio "$g" "$c" || echo - )" \
        "$( [ -n "$w" ] && ratio "$w" "$c" || echo - )" "$mark"
    fi
  done

  # ── startup: what a caller pays per invocation (Claude Code pays this per tool call) ──
  if [ -n "$deployed" ]; then pair=$(startup_pair); c=${pair% *}; d=${pair#* }; else c=$(startup "$cs"); fi
  g=""; [ -n "$gitbash" ] && g=$(startup "$gitbash")
  w=""; [ -n "$wsl" ] && w=$(startup "${wslcmd[@]}")
  if [ -n "$deployed" ]; then
    printf '%-11s %10s %10s %8s %10s %10s   %8s %8s\n' startup "$c" "$d" "$(change "$c" "$d")" "${g:--}" "${w:--}" \
      "$( [ -n "$g" ] && ratio "$g" "$c" || echo - )" \
      "$( [ -n "$w" ] && ratio "$w" "$c" || echo - )"
  else
    printf '%-11s %10s %10s %10s   %8s %8s\n' startup "$c" "${g:--}" "${w:--}" \
      "$( [ -n "$g" ] && ratio "$g" "$c" || echo - )" \
      "$( [ -n "$w" ] && ratio "$w" "$c" || echo - )"
  fi
  echo "  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost."
  echo "  startup = bash -c 'exit 0', median of $STARTUP_SAMPLES samples, each the total of $STARTUP_N consecutive launches / $STARTUP_N."
  baseline after

  # ── the outputs must agree, or a time means nothing ──────────────────────────
  echo
  echo "output agreement:"
  local a ok
  for b in loop arith func strings coreutils pipeline find; do
    s="$here/$b.sh"
    [ -f "$s" ] || continue
    a=$("$cs" "$s" 2>/dev/null)
    ok="C#Bash only"
    if [ -n "$gitbash" ]; then
      if [ "$a" = "$("$gitbash" "$s" 2>/dev/null)" ]; then ok="= Git Bash"; else ok="DIFFERS from Git Bash"; fi
    fi
    if [ -n "$deployed" ]; then
      if [ "$a" = "$("$deployed" "$s" 2>/dev/null)" ]; then ok="$ok, = deployed"; else ok="$ok, DIFFERS from deployed"; fi
    fi
    if [ -n "$wsl" ]; then
      if [ "$a" = "$(MSYS2_ARG_CONV_EXCL='*' "${wslcmd[@]}" -c "BENCH_DIR=$(to_wsl "$here") . $(to_wsl "$s")" 2>/dev/null)" ]; then ok="$ok, = WSL"; else ok="$ok, DIFFERS from WSL"; fi
    fi
    printf '  %-11s %s\n' "$b" "$ok"
  done
}

# Every run is logged, so runs compare over time. The table goes to the terminal as it is produced.
log="$here/results.md"
[ -f "$log" ] || printf '# compare3.sh results\n\nAppended by every run of `tests/bench/compare3.sh`. Newest last. Do not edit by hand.\n' > "$log"
out="$(mktemp)"
report | tee "$out"
{ printf '\n## %s\n\n```\n' "$(date '+%Y-%m-%d %H:%M')"; cat "$out"; printf '```\n'; } >> "$log"
rm -f "$out"
echo
echo "appended to $log"
