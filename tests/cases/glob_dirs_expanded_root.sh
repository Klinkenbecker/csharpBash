# 2026-12-01 (lantern-91): a directories-only glob (`*/`, `[ab]/`) whose folders came from an expansion holding `.`
# or `-` ("$R"/*/, $R/*/, "$S"*/) stayed literal from build 851 on: those characters arrive marked from an expansion,
# and the directories-only check looked for the marked path on disk, so nothing matched. GNU bash expands every form.
# Expected output: GNU bash 5.1's (WSL); paths printed relative to the case's own folder.
base=$(mktemp -d) && cd "$base" || exit 1
show() { local p; for p in "$@"; do printf '%s ' "${p#"$base"/}"; done; echo; }
R=$base/lantern-58.p4/globtest
mkdir -p "$R/a" "$R/b" && touch "$R/f.txt"
show "$R"/*/
show $R/*/
S="$R/"; show "$S"*/
show "$R"/[ab]/
show "$R"/*
show lantern-58.p4/globtest/*/
cd / && rm -rf "$base" && echo removed
