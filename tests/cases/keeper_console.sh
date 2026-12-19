# 2026-12-19: the session's keeper. A shell started with no console (as Claude Code starts its tool shell) attaches to its
# parent's keeper, a hidden console set to 65001 that every call of that parent shares, and its programs inherit it.
# Proof of the sharing: the first call leaves the console at 437; the second call, started by the same parent
# (launch --repeat), finds it so, sets it back and warns. Without a keeper each call has a console of its own and nothing
# carries over. Inside one call, a change is caught at the next program the same way. Expected output: authored
# (Windows-specific; GNU has no console). The warning's wording is a draft.
fx="$PWD/../tools/launch/bin/launch.exe"
d=$(mktemp -d) && cd "$d" || exit 1
cat > call.sh <<'EOS'
printf 'chcp: %s\n' "$(C:/Windows/System32/cmd.exe /d /c chcp | tr -dc 0-9)"
C:/Windows/System32/cmd.exe /d /c 'chcp 437' > /dev/null
EOS
cat > inside.sh <<'EOS'
C:/Windows/System32/cmd.exe /d /c 'chcp 850' > /dev/null
printf 'echo: %s\n' "$(C:/Windows/System32/cmd.exe /d /c 'echo ─' | od -An -tx1 | tr -d ' \n')"
EOS
echo "--- two calls from one parent"
"$fx" --detached --repeat 2 --timeout 30 --stderr out --print --cwd "$PWD" --cmdline "\"$BASH\" call.sh"
echo "--- a change inside one call"
"$fx" --detached --timeout 30 --stderr out --print --cwd "$PWD" --cmdline "\"$BASH\" inside.sh"
cat > folder.sh <<'EOS'
if [ -d w ]; then rm -rf w && echo "the first call's folder removed"; else mkdir w && cd w && C:/Windows/System32/HOSTNAME.EXE > /dev/null; fi
EOS
echo "--- the folder the keeper was started in, removed by the next call (the keeper holds no folder)"
"$fx" --detached --repeat 2 --timeout 30 --stderr out --print --cwd "$PWD" --cmdline "\"$BASH\" folder.sh"
cd / && rm -rf "$d"
