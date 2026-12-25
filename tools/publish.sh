#!/usr/bin/env bash
# Publish: bring GitHub's main up to the committed hg tree (hg is the development VCS; git only mirrors it).
#
#   bash tools/publish.sh <message-file> <token-file>      (on the architect's "push"; C#Bash or Git Bash)
#
# Any bash runs it. Until 2026-10-14 it refused C#Bash, a guard copied from compare3.sh with no reason of its
# own; every command form here was then run under Git Bash, the deployed C#Bash and the next one with identical
# results: the history table byte for byte, the staging list, base64 and the token mask (DECISIONS 2026-10-14).
#
# A CONTRACT TOOL (2026-10-12, the architect: "repetitive tools here need to be contracts, period").
# Until then each push was done by hand. Before it runs, by the push rule of 2026-10-10 ("another
# benchmark and a doc review first"): `tests/bench/compare3.sh` on the DEPLOYED build (checked here: the
# newest such table in results.md must carry dist/Bash.exe's stamp), and the doc review committed in hg
# (README's performance table from that run and its figures, docs/PERFORMANCE.md's prose from it, the case
# count in README and docs/DEVELOPING.md, ARCHITECTURE, IMPLEMENTATION; the README split 2026-10-29). The
# message file is the git commit message: its first line must be "C#Bash at hg rev <tip>: <headline>".
# It runs one way:
#   1. the hg tree must be clean; tip = rev N;
#   2. the benchmark check above;
#      then the suite WITH A CONSOLE on the deployed dist/Bash.exe (the binary the release ships): any failure stops
#      here, before anything is written or pushed. tools/deploy.sh ran it detached on that binary before the swap
#      (the architect, 2026-11-01: "On deploy, keep 'detatched mode' run, drop 'console mode'. On publish, add
#      'console mode' (detached should have already been run)."). The cases are the tip's: a case for a fix that is
#      committed but not deployed fails here, as it should (the published tests would not pass on the published binary);
#   3. MERCURIAL_HISTORY.md: the table regenerated from `hg log N:0` (`|` in a summary escaped as `\|`)
#      and the changeset count; mercurial-history.hg: `hg bundle --all`, verified by unbundling it into
#      a fresh repository and comparing the tip. Both are ignored by hg and exist only in git;
#   4. git stages EXACTLY hg's tracked files (those .gitignore does not exclude), the two history files
#      and deletions; any other untracked file is listed and never added;
#   5. commit with the message file; push with the token as an http.extraHeader given on the command
#      line only (the form measured 2026-09-14 on git 2.28, whose credential prompt needed /dev/tty and which predates
#      GIT_CONFIG_COUNT; it still works on the PortableGit 2.56 named below, so it stayed),
#      output masked; then the header must be absent from git config and the remote main must be HEAD;
#   6. tools/release.sh: GitHub release hg-<tip>, its assets the installer csharpBash-setup.exe, built from the deployed
#      dist/Bash.exe, and its .sha256, downloaded back and checked (2026-10-29, the installer plan's phase 1; the token on
#      curl's stdin, never a command line); made only when the newest release lacks this Bash.exe or this Wombat build
#      (installer/wombat.build). Bash.exe alone is no longer an asset (the architect, 2026-11-07).
# The token is briefly visible on git's command line to processes of the same user.
set -u
root="$(cd "$(dirname "$0")/.." && pwd)"
cd "$root" || exit 2
die() { echo "publish: $*" >&2; exit 2; }
# git (PortableGit) is configured, never searched for: it is reached by path here, in tools/release.sh and in the
# benchmark (the architect, 2026-10-19, before release.sh: here and in the benchmark only). The same git.exe this script
# used from PATH until then. Wombat's git.exe comes first on a C#Bash session's PATH, but these scripts do not use it.
. "$root/tools/build-config.sh"; build_config git   # this machine's git.exe: tools/build.config (2026-12-01)
GIT=$bc_git
[ -x "$GIT" ] || die "Git not found at $GIT (git in tools/build.config)"
[ $# -eq 2 ] || die "usage: tools/publish.sh <message-file> <token-file>"
msg=$1; tokfile=$2
[ -s "$msg" ] || die "no message file: $msg"
[ -s "$tokfile" ] || die "no token file: $tokfile"

# 1. clean hg tree
dirty=$(hg status -mard) || die "hg status failed"
[ -z "$dirty" ] || die "the hg tree has uncommitted changes; commit first:
$dirty"
tip=$(hg id -n); node=$(hg id -i)
first=$(head -1 "$msg")
[[ "$first" == "C#Bash at hg rev $tip: "* ]] || die "the message's first line must start 'C#Bash at hg rev $tip: ' (it is: $first)"

# 2. the benchmark of the deployed build
stamp=$("$root/dist/Bash.exe" --version 2>/dev/null | tail -1 | sed 's/^ *//')
bench=$(awk '/^C#Bash +: .*\[dist \(deployed\)\]/{want=1} want && /C#Bash build/{print; want=0}' tests/bench/results.md | tail -1 | sed 's/^ *//')
[ "$bench" = "$stamp" ] || die "the newest compare3 run on the deployed build is for '$bench', but dist/Bash.exe is '$stamp': run tests/bench/compare3.sh first"
echo "publish: hg rev $tip ($node); benchmark of the deployed build ($stamp) found"
# and the advantage graph redrawn with that build (the architect, 2026-11-14: "We should generate this graph each
# publish"): the doc review runs `tools/perf-history.sh --add` after updating README's table
built=${stamp##* }
cut -f1 docs/perf-history.tsv | grep -qx "$built" || die "docs/perf-history.tsv has no rows for build $built: run tools/perf-history.sh --add in the doc review"
echo "publish: the advantage graph carries build $built"
res=$(bash "$root/tests/run-tests.sh" --interpreter "$root/dist/Bash.exe" < /dev/null 2>&1 | grep -E 'passed, [0-9]+ failed' | tail -1)   # run-tests.ps1 until 2026-11-14
echo "publish: suite (console) on the deployed build: $res"
[[ "$res" == *" 0 failed" ]] || die "the suite failed on dist/Bash.exe with a console; nothing published"

# 3. the history files
count=$((tip + 1))
{ sed -n '1,/^|----:|/p' MERCURIAL_HISTORY.md | sed "s/[0-9]\{1,\} changesets\./$count changesets./"
  hg log -r "$tip:0" --template '{rev}\t{date|shortdate}\t{desc|firstline}\n' |
  while IFS=$'\t' read -r r d s; do s=${s//|/\\|}; printf '| %s | %s | %s |\n' "$r" "$d" "$s"; done
} > MERCURIAL_HISTORY.md.new || die "could not write the history table"
mv MERCURIAL_HISTORY.md.new MERCURIAL_HISTORY.md
rm -f mercurial-history.hg
hg bundle --all mercurial-history.hg -q || die "hg bundle failed"
chk=$(mktemp -d)
( cd "$chk" && hg init -q v && cd v && hg unbundle -q "$root/mercurial-history.hg" && hg log -r tip --template '{node|short}' ) > "$chk/tip" 2>/dev/null
[ "$(cat "$chk/tip")" = "$node" ] || { rm -rf "$chk"; die "the bundle does not unbundle to tip $node"; }
rm -rf "$chk"
echo "publish: MERCURIAL_HISTORY.md ($count changesets) and mercurial-history.hg (verified) written"

# 4. stage exactly what hg tracks
mapfile -t tracked < <(hg files | tr '\\' '/')
mapfile -t ignored < <(printf '%s\n' "${tracked[@]}" | "$GIT" check-ignore --stdin 2>/dev/null)
"$GIT" add -u || die "git add -u failed"
"$GIT" add -- MERCURIAL_HISTORY.md mercurial-history.hg || die "git add of the history files failed"
printf '%s\n' "${tracked[@]}" | grep -vxF -f <(printf '%s\n' "${ignored[@]}" "") | tr '\n' '\0' | xargs -0 "$GIT" add -- || die "git add failed"
stray=$("$GIT" ls-files --others --exclude-standard)
[ -n "$stray" ] && printf 'publish: NOT published (untracked in hg):\n%s\n' "$stray" | sed 's/^/  /'

# 5. commit and push
"$GIT" commit -q -F "$msg" || die "git commit failed"
head=$("$GIT" rev-parse HEAD)
token=$(tr -d '\r\n' < "$tokfile")
auth=$(printf 'Klinkenbecker:%s' "$token" | base64 | tr -d '\n')
"$GIT" -c credential.helper= -c "http.https://github.com/.extraHeader=Authorization: Basic $auth" push origin main 2>&1 | sed "s#$token#***#g; s#$auth#***#g"
unset token auth
[ -z "$("$GIT" config --get-all http.https://github.com/.extraHeader)" ] || die "an extraHeader is in git config: remove it NOW"
remote=$("$GIT" ls-remote origin refs/heads/main | cut -f1)
[ "$remote" = "$head" ] || die "the push did not land: remote main is $remote, HEAD is $head"
echo "publish: GitHub main = git $("$GIT" rev-parse --short HEAD) = hg rev $tip"

# 6. the release: the installer built from the deployed Bash.exe, and its .sha256, attached to GitHub release hg-<tip>
#    (docs/installer-plan.md, phase 1), made only when the newest release lacks this Bash.exe or this Wombat build; its
#    own contract tool, so a release that fails after the push above can be retried alone
bash "$root/tools/release.sh" "$tokfile"; rrc=$?
[ $rrc -ne 3 ] || die "published and released, but the installer test on GitHub failed or did not start (above): whether to retract the release is the architect's"
[ $rrc -eq 0 ] || die "pushed, but the release failed: retry with 'bash tools/release.sh <token-file>'"
