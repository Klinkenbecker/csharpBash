#!/usr/bin/env bash
# The published installer, tested as a user gets it: downloaded from its public link and really installed on a machine
# that has never had C#Bash. Run by .github/workflows/installer.yml on GitHub's Windows machines, by Git Bash, so
# the shell under test does not judge itself.
#
#   bash tests/installer/published.sh [hg-<rev>]     (no tag: the latest release)
#
# IT REALLY INSTALLS: it changes this user's PATH and deletes ~/.bash. It refuses to run outside GitHub Actions, and
# where ~/.bash already exists. (tools/installer.sh has the check that is safe anywhere, a redirected install.)
# Not tested here: Microsoft Defender (the workflow's other job) and the installer's window.
# Exit 0: every check passed; 1: one or more failed, each on a line of its own; 2: it could not run.
# Control: hg-1197's installer writes PATH back as REG_SZ, so a run for that tag must fail.
set -u
repo=Klinkenbecker/csharpBash
key='HKCU\Environment'
die() { echo "published: $*" >&2; exit 2; }
[ "${GITHUB_ACTIONS:-}" = true ] || die "this really installs and deletes ~/.bash: it runs on GitHub's machines only"
home=$HOME/.bash bin=$HOME/.bash/bin
[ ! -e "$home" ] || die "$home is already there: not a clean machine"
work=$(mktemp -d) || die "no temp folder"

passed=0 failed=0
check() { # check <what> <command...>
	local what=$1; shift
	if "$@"; then passed=$((passed + 1)); echo "ok    $what"
	else failed=$((failed + 1)); echo "FAIL  $what"; fi
}
is() { [ "$1" = "$2" ] || { echo "      got '$1', expected '$2'"; return 1; }; }
has() { grep -qF -- "$2" "$1" || { echo "      no '$2' in the report"; return 1; }; }

# ── the user's PATH, as the registry holds it (nothing expanded) ──
path_type() { reg query "$key" //v Path 2>/dev/null | tr -d '\r' | awk 'tolower($1) == "path" { print $2 }'; }
path_raw() { reg query "$key" //v Path 2>/dev/null | tr -d '\r' | awk 'tolower($1) == "path" { sub(/^ *[^ ]+ +REG_[A-Z_]+ +/, ""); print }'; }
path_count() { path_raw | tr ';' '\n' | WANT=$1 awk 'tolower($0) == tolower(ENVIRON["WANT"]) { n++ } END { print n + 0 }'; }
path_set() { reg add "$key" //v Path //t REG_EXPAND_SZ //d "$1" //f > /dev/null || die "cannot set PATH"; }

# ── the release ──
api() { curl -sSfL ${GH_TOKEN:+-H "Authorization: Bearer $GH_TOKEN"} "https://api.github.com/repos/$repo/$1"; }
fetch() { # fetch <tag>: its installer into $work/<tag>, checked against its .sha256
	local url="https://github.com/$repo/releases/download/$1" f=csharpBash-setup.exe
	mkdir -p "$work/$1" &&
		curl -sSfL --retry 3 -o "$work/$1/$f" "$url/$f" &&
		curl -sSfL --retry 3 -o "$work/$1/$f.sha256" "$url/$f.sha256" &&
		( cd "$work/$1" && sha256sum -c --quiet "$f.sha256" )
}
api "releases?per_page=30" > "$work/releases.json" || die "cannot list the releases"
tag=${1:-}
[ -n "$tag" ] || tag=$(jq -r '[.[] | select((.draft or .prerelease) | not)][0].tag_name' "$work/releases.json")
older=$(jq -r --arg t "$tag" '[.[] | select(.draft | not) | .tag_name] as $all | ($all | index($t)) as $i |
	if $i == null then "" else $all[$i + 1] // "" end' "$work/releases.json" | tr -d '\r')
tag=${tag%$'\r'}
body=$(jq -r --arg t "$tag" '.[] | select(.tag_name == $t) | .body' "$work/releases.json" | tr -d '\r')
[ -n "$body" ] || die "no release $tag among the newest 30"
stamp=$(sed -n 's/^csharpBash-setup\.exe installs \(C#Bash build .*\) (Native AOT.*/\1/p' <<< "$body")
sum=$(sed -n 's/^csharpBash-setup\.exe installs .*SHA-256: \([0-9a-f]\{64\}\)).*/\1/p' <<< "$body")
[ -n "$stamp" ] && [ -n "$sum" ] || die "the text of release $tag does not name its build"
echo "published: $tag ($stamp); the release before it: ${older:-none}"
fetch "$tag" || die "the installer of $tag did not download, or does not match its .sha256"
setup=$work/$tag/csharpBash-setup.exe
version() { "$bin/Bash.exe" --version < /dev/null 2>/dev/null | tr -d '\r' | tail -1 | sed 's/^ *//'; }
installed() { # installed <when>: the released build is there, whole, and runs
	check "$1: Bash.exe is $stamp" is "$(version)" "$stamp"
	check "$1: Bash.exe has the SHA-256 the release names" is "$(sha256sum < "$bin/Bash.exe" | cut -c1-64)" "$sum"
	check "$1: sh.exe is the same file" [ "$bin/sh.exe" -ef "$bin/Bash.exe" ]
	check "$1: git.exe is wombat.exe" [ "$bin/git.exe" -ef "$bin/wombat.exe" ]
}

report() { tr -d '\r' | grep -E '^  .*(written|left alone|hard link|copy of|PATH:)|^Done'; }   # what was done, line by line
log_agrees() { # log_agrees <output>: <installer>.log ends with this run, saying the same
	[ -s "$setup.log" ] || { echo "      no $setup.log"; return 1; }
	is "$(awk '/^=====/ { last = "" } { last = last $0 "\n" } END { printf "%s", last }' "$setup.log" | report)" "$(report < "$1")"
}

# ── 1. a first install, every question at its default: PATH untouched ──
old='%USERPROFILE%\published-test;C:\published test'
path_set "$old"
"$setup" --silent < /dev/null > "$work/1.txt" 2>&1; rc=$?
echo "== 1. first install, --silent"; cat "$work/1.txt"
check "first install: exit 0" is $rc 0
check "first install: its log says the same as its output" log_agrees "$work/1.txt"
installed "first install"
for f in KNOWN_ISSUES.md KNOWN_LIMITATIONS.md USING.md bin/claude.cmd etc/gitconfig etc/csharpBash.config wombat/README.md; do
	check "first install: $f is there" [ -s "$home/$f" ]
done
check "first install: KNOWN_ISSUES.md names the build" grep -qF "$stamp" "$home/KNOWN_ISSUES.md"
check "first install: PATH unchanged" is "$(path_type) $(path_raw)" "REG_EXPAND_SZ $old"

# ── 2. the installed shell works ──
echo "== 2. the installed shell"
run() { "$bin/$1" -c "$2" < /dev/null 2>&1 | tr -d '\r'; }
check "a pipeline" is "$(run Bash.exe 'printf "%s\n" b a c | sort | tr -d "\n"')" abc
check "a Windows program's output and status" is "$(run Bash.exe 'cmd.exe //c "echo hi& exit 7"; echo $?' | tr '\n' ' ')" "hi 7 "
check "UTF-8 through a pipe" is "$(run Bash.exe 'printf "\u00e9\u20ac" | cat')" "$(printf '\xc3\xa9\xe2\x82\xac')"
check "sh.exe" is "$(run sh.exe 'echo $((6 * 7))')" 42
check "git.exe is Wombat" grep -qi wombat <<< "$("$bin/git.exe" --version < /dev/null 2>&1)"

# ── 3. again, answering yes to the PATH question ──
echo "== 3. again, PATH: yes"
echo '# a setting of the user' >> "$home/etc/csharpBash.config"
printf 'y\n' | "$setup" > "$work/3.txt" 2>&1; rc=${PIPESTATUS[1]}
cat "$work/3.txt"
check "PATH yes: exit 0" is "$rc" 0
check "PATH yes: its log says the same as its output" log_agrees "$work/3.txt"
check "PATH yes: the folder is on PATH, once" is "$(path_count "$USERPROFILE\\.bash\\bin")" 1
check "PATH yes: the entry with a %variable% is kept as written" is "$(path_count '%USERPROFILE%\published-test')" 1
check "PATH yes: the other entry is kept" is "$(path_count 'C:\published test')" 1
check "PATH yes: PATH still expands %variables%" is "$(path_type)" REG_EXPAND_SZ
check "PATH yes: the user's csharpBash.config is kept" grep -qxF '# a setting of the user' "$home/etc/csharpBash.config"
"$setup" --silent < /dev/null > "$work/3b.txt" 2>&1; rc=$?
check "a third install: exit 0" is $rc 0
check "a third install: the same version again changes nothing" has "$work/3b.txt" "Done. 0 files installed,"
check "a third install: the folder is still on PATH once" is "$(path_count "$USERPROFILE\\.bash\\bin")" 1

# the input ends at the PATH question: its default, no; the install itself is done
path_set "$old"
"$setup" < /dev/null > "$work/3c.txt" 2>&1; rc=$?
check "input ends at the PATH question: exit 0" is $rc 0
check "input ends at the PATH question: PATH unchanged" is "$(path_type) $(path_raw)" "REG_EXPAND_SZ $old"

# ── 4. over the release before it, while that one is running ──
if [ -n "$older" ]; then
	echo "== 4. over $older, a shell of it running"
	rm -rf "$home"; path_set "$old"
	fetch "$older" || die "the installer of $older did not download"
	"$work/$older/csharpBash-setup.exe" --silent < /dev/null > "$work/4a.txt" 2>&1 || die "the installer of $older failed"
	was=$(version); echo "installed: $was"
	"$bin/Bash.exe" -c 'sleep 30; echo ended' < /dev/null > "$work/running.txt" 2>&1 & running=$!
	sleep 2
	"$setup" --silent < /dev/null > "$work/4b.txt" 2>&1; rc=$?
	cat "$work/4b.txt"
	check "upgrade: exit 0" is $rc 0
	installed "upgrade"
	wait $running
	check "upgrade: the shell that was running went on to its end" is "$(tr -d '\r' < "$work/running.txt")" ended
fi

echo "published: $tag: $passed passed, $failed failed"
[ $failed -eq 0 ]
