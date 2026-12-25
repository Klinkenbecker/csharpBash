#!/usr/bin/env bash
# The installer test on GitHub's machines (.github/workflows/installer.yml) for one release: started, waited for, reported,
# and recorded in tests/installer/results.md (commit it: when tools/publish.sh ran this, it goes out with the next publish).
#
#   bash tools/installer-test.sh <token-file> hg-<rev> [--ref <branch>] [--built-with <text>]
#
# tools/release.sh runs it once a release's installer is up, naming the InstallGen it was built with; or by hand. --ref: the
# branch whose workflow and test are run (default main).
# The token needs "Actions: Read and write". It reaches curl on its standard input, as in tools/release.sh.
# Exit 0: every job passed, or no result within the limit (said so: GitHub was slow, which is no verdict); 1: a job failed;
# 2: it could not be started. A failure retracts nothing: the release is out, and whether it is retracted is the
# architect's (2026-12-24: publish first, test after, retract if flagged).
set -u
root="$(cd "$(dirname "$0")/.." && pwd)"
cd "$root" || exit 2
die() { echo "installer-test: $*" >&2; exit 2; }
LIMIT_S=900   # GitHub's own limit for each job is 15 minutes; a run takes about 4
EVERY_S=15
usage="usage: tools/installer-test.sh <token-file> hg-<rev> [--ref <branch>] [--built-with <text>]"
[ $# -ge 2 ] || die "$usage"
tokfile=$1 tag=$2 ref=main built="not given"; shift 2
while [ $# -gt 0 ]; do
	[ $# -ge 2 ] || die "$usage"
	case $1 in
		--ref) ref=$2 ;;
		--built-with) built=$2 ;;
		*) die "$usage" ;;
	esac
	shift 2
done
[ -s "$tokfile" ] || die "no token file: $tokfile"
[[ $tag =~ ^hg-[0-9]+$ ]] || die "not a release tag: $tag"
results=tests/installer/results.md
[ -f "$results" ] || die "no $results"
A=https://api.github.com/repos/Klinkenbecker/csharpBash/actions
api() { printf 'header = "Authorization: Bearer %s"\n' "$(tr -d '\r\n' < "$tokfile")" | curl -s --config - "$@"; }
newest() { api "$A/workflows/installer.yml/runs?event=workflow_dispatch&per_page=1" | jq -r '.workflow_runs[0].id // 0'; }

before=$(newest)
[[ $before =~ ^[0-9]+$ ]] || die "cannot list the workflow's runs"
code=$(api -o /dev/null -w '%{http_code}' -X POST "$A/workflows/installer.yml/dispatches" -d "{\"ref\":\"$ref\",\"inputs\":{\"tag\":\"$tag\"}}")
[ "$code" = 204 ] || die "GitHub did not start it: HTTP $code"
run=$before
for ((t = 0; t < 60 && run <= before; t += 3)); do sleep 3; run=$(newest); [[ $run =~ ^[0-9]+$ ]] || run=$before; done
[ "$run" -gt "$before" ] || die "started, but its run did not appear within a minute"
url=https://github.com/Klinkenbecker/csharpBash/actions/runs/$run
echo "installer-test: $tag: started, $url"

status=""
for ((t = 0; t < LIMIT_S; t += EVERY_S)); do
	status=$(api "$A/runs/$run" | jq -r '.status // empty')
	[ "$status" = completed ] && break
	sleep $EVERY_S
done

# each job: its outcome, and what its log says: published.sh's count and failed checks, the defender job's verdict
lines="" failed=0
while IFS=$'\t' read -r id name outcome; do
	said=""
	if [ "$status" = completed ]; then
		log=$(api -L "$A/jobs/$id/logs" | tr -d '\r' | sed 's/^[^ ]* //')
		said=$(sed -n 's/^published: [^:]*: \([0-9]* passed, [0-9]* failed\)$/\1/p; s/^\(nothing of ours was flagged\)$/\1/p' <<< "$log" | head -1)
	fi
	lines+="- $name: $outcome${said:+ ($said)}"$'\n'
	[ "$status" = completed ] && [ "$outcome" != success ] || continue
	failed=1
	lines+=$(sed -n -e 's/^FAIL  \(.*\)/  - FAIL: \1/p' -e '/exit code/!s/^##\[error\]\(.*\)/  - \1/p' <<< "$log")$'\n'
done < <(api "$A/runs/$run/jobs?per_page=50" | jq -r '.jobs | sort_by(.name)[] | "\(.id)\t\(.name)\t\(.conclusion // .status)"')
[ -n "$lines" ] || die "cannot read the jobs of $url"
lines=$(grep -v '^$' <<< "$lines")
if [ "$status" != completed ]; then verdict="NO RESULT YET after $((LIMIT_S / 60)) minutes"
elif [ $failed = 1 ]; then verdict=FAILED
else verdict=PASSED; fi

printf '\n## %s: %s\n\n- %s, %s%s\n- installer built with: %s\n%s\n- by hand, Windows 10, a browser download with Defender on: not yet\n' \
	"$tag" "$verdict" "$(date '+%Y-%m-%d %H:%M')" "$url" "$([ "$ref" = main ] || echo ", branch $ref")" "$built" "$lines" >> "$results" ||
	echo "installer-test: could not record it in $results" >&2
sed 's/^/installer-test:   /' <<< "$lines"
echo "installer-test: $tag: $verdict: $url (recorded in $results: commit it)"
[ $failed = 0 ]
