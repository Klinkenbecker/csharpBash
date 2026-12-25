# C#Bash - A bash designed for Windows and Claude

You don't need WSL, MSYS2, Cygwin or .NET: it is one program. It also runs nearly 80 of the everyday Unix commands itself (`grep`, `sed`, `awk`, `ls`, `find`, `sort` and the rest), so a script doesn't start a new Windows process for every command in it.

It was built to be the shell Claude Code uses on Windows. Claude Code starts a fresh shell for every tool call, and that is exactly what C#Bash is fast at.

**Download:** [the installer, `csharpBash-setup.exe`](https://github.com/Klinkenbecker/csharpBash/releases/latest/download/csharpBash-setup.exe) (one file, no .NET runtime needed; it installs `Bash.exe`, `sh.exe`, Wombat's `wombat.exe` and `git.exe` (Wombat is a git-compatible tool for Windows), a start file, that build's [known issues](KNOWN_ISSUES.md) and [limitations](KNOWN_LIMITATIONS.md), and the guide [Using C#Bash](docs/USING.md): [step 2 below](#use-it-with-claude-code) lists them) · [all releases](https://github.com/Klinkenbecker/csharpBash/releases), each with its SHA-256. Releases up to hg-657 also carried `Bash.exe` on its own.

> **Provenance, stated plainly.** The architecture was human-directed; the code was written, tested, and optimized by Claude (Anthropic). It was developed under **Mercurial**: the full commit history is in [`MERCURIAL_HISTORY.md`](MERCURIAL_HISTORY.md), and the real repository ships as the `mercurial-history.hg` bundle (`hg unbundle mercurial-history.hg`). The story behind it: [*It's moosh all the way down*](https://www.linkedin.com/pulse/its-moosh-all-way-down-guy-mcilroy-mer9c/).

**Money talks, bullshit walks:**

| benchmark (seconds) | C#Bash | Git® Bash | WSL bash | vs Git® | vs WSL |
|---|---:|---:|---:|---:|---:|
| `loop` — 200 k `while` iterations | **0.167** | 1.463 | 0.390 | 8.8× | 2.3× |
| `arith` — 200 k `$(( ))` evaluations | **0.245** | 2.041 | 0.585 | 8.3× | 2.4× |
| `func` — 100 k function calls | **0.217** | 2.252 | 0.544 | 10.4× | 2.5× |
| `loop_big` — 2 M iterations | **1.460** | 18.445 | 3.367 | 12.6× | 2.3× |
| `strings` — 20 k rounds of 25 parameter expansions | **0.153** | 1.797 | 0.552 | 11.7× | 3.6× |
| `coreutils` — 900 `basename`/`dirname`/`wc` calls | **0.041** | 10.000 | 0.809 | **244×** | 19.7× |
| `pipeline` — `grep\|sed\|sort\|uniq\|awk` over 50 k lines | **0.097** | 0.280 | 0.137 | 2.9× | 1.4× |
| `find` — walk 400 files | **0.015** | 0.138 | 0.233 | 9.2× | 15.5× |
| startup — `bash -c 'exit 0'` | **0.0065** | 0.0192 | 0.0842 | 3.0× | 13.0× |

Every row gives the same output in all three shells, so a fast wrong answer can't count as a win. Where the speed
comes from:

- **No new process per command.** The `coreutils` row runs 900 small commands. Under Git® Bash (PortableGit's bash) that is 900 Windows
  processes; under C#Bash it is none.
- **It starts fast:** 6.5 ms, against 19.2 ms for PortableGit's bash or WSL's 84.2 ms. Claude Code pays that on every call.
- **It remembers where programs are.** On Windows, finding a program on a long PATH is slow, and not finding one is
  slower still. C#Bash remembers both, so a simple Claude Code call takes about 11 ms in all.

The `pipeline` lead over Git® Bash moves the most from run to run: 1.5× to 3.5× in the last four, because Git® Bash's own
time does ([why this row moves](docs/PERFORMANCE.md#caveats)).

How it is measured, the caveats, and where each millisecond of a call goes: [Performance](docs/PERFORMANCE.md).

## Architecture

A classic four-stage pipeline: **lexer → parser → AST → tree-walking evaluator**, in C# on .NET 10 (since build 847;
.NET 8 before), published as one Native AOT executable. Building it: the .NET 10 SDK and the Visual Studio C++ build
tools, both free ([the supported toolchain](docs/DEVELOPING.md#the-supported-toolchain)).

![Pipeline](docs/pipeline.svg)

- [`ARCHITECTURE.md`](ARCHITECTURE.md) — the conceptual model (including how it maps onto GNU bash's own modules, and where Windows forces it to diverge).
- [`IMPLEMENTATION.md`](IMPLEMENTATION.md) — the class/method map and an end-to-end walk-through.

## Use it with Claude Code

**With the installer:**

1. Download [`csharpBash-setup.exe`](https://github.com/Klinkenbecker/csharpBash/releases/latest/download/csharpBash-setup.exe)
   and its [`csharpBash-setup.exe.sha256`](https://github.com/Klinkenbecker/csharpBash/releases/latest/download/csharpBash-setup.exe.sha256),
   and compare them (`certutil -hashfile csharpBash-setup.exe SHA256`). It is not code-signed, so Windows may warn
   about it the first time.
2. Run it. It puts `Bash.exe`, `sh.exe` (a hard link to it), `wombat.exe` with `git.exe` a hard link to it (Wombat, a git-compatible tool for Windows: what it does not do yet is handed on to the next git C#Bash finds, see [Using C#Bash](docs/USING.md#the-fallback-chain)) and a start file, `claude.cmd`, in `%USERPROFILE%/.bash/bin`,
   and asks `Add [<that folder>] to your PATH? [y/N]` (say yes only if you want `bash`, `sh` and that `git` in cmd and
   PowerShell). Run it again to repair or upgrade, even while C#Bash is running. Beside `bin`, in `%USERPROFILE%/.bash`,
   it puts [`KNOWN_ISSUES.md`](KNOWN_ISSUES.md), the known issues of the build it installs, and
   [`KNOWN_LIMITATIONS.md`](KNOWN_LIMITATIONS.md), its known limitations, each with the way that works, and [`USING.md`](docs/USING.md), the guide to using C#Bash, with a section for an AI assistant; in `wombat`,
   Wombat's own `README.md`, `KNOWN_ISSUES.md`, `KNOWN_LIMITATIONS.md` and `docs/USING.md`; and in `etc`, git's settings for it: a
   `gitconfig` with `core.symlinks = false` and an empty `gitattributes`. These are git's system settings, replaced at
   every install: put your own in `%USERPROFILE%/.gitconfig`. Also in `etc`, C#Bash's own settings,
   `csharpBash.config`, every setting commented out and showing its built-in value: it is written only when there is
   none, and an install never replaces it ([what it holds](docs/USING.md#the-fallback-chain)).
3. Start Claude Code with `%USERPROFILE%/.bash/bin/claude.cmd` (your arguments pass through: `--resume` and the rest).
   It gives that session C#Bash as its shell and nothing else on the machine changes. It also chooses the git Claude
   Code itself runs (its own branch and status checks, in the background, not the git your commands get): by default
   the first `git.exe` on your PATH, looked up once at the start, so Claude Code never searches your whole PATH for it.
   To change that, set `BASH_CLAUDE_GIT` to `none` (no git for Claude Code) or to a `git.exe` or its folder, in your
   own launcher or with `setx`, never inside `claude.cmd`, which every install rewrites. A full git gives Claude Code
   its view of the repository at about 25 ms a call; `none` runs nothing and leaves that view empty
   ([details, and which to choose](docs/USING.md#start-claude-code-with-a-path-of-one-folder-the-git-it-runs)).
4. Check it: in the session, type `! bash --version`. Its last line must read `C#Bash build …`.

To remove it, delete `%USERPROFILE%/.bash` (everything it installed, and its own files there: its remembered lookups,
its log, your `etc/csharpBash.config`), and its PATH entry, if you added one.

**Without the start file:**

1. Run the installer (step 2 above): `Bash.exe` is then in `%USERPROFILE%/.bash/bin`.
2. Point Claude Code at it, from a Command Prompt: `setx CLAUDE_CODE_GIT_BASH_PATH "%USERPROFILE%/.bash/bin/Bash.exe"`.
3. Restart Claude Code, and check with `! bash --version` (the last line must read `C#Bash build …`).

Without the start file, Claude Code searches your whole PATH for `git` each time it runs it, and `BASH_CLAUDE_GIT` has
no effect.

**If it is not C#Bash:** without `CLAUDE_CODE_GIT_BASH_PATH`, Claude Code runs the first `bash.exe` on PATH. With
WSL installed that is its launcher, `C:/Windows/System32/bash.exe`, which Windows puts on PATH ahead of any folder of
yours; with Git® for Windows on PATH, it may be PortableGit's bash. You need not reorder PATH: make sure the variable reaches
Claude Code. `setx` changes only programs started afterwards, so open a NEW terminal before starting Claude Code; or
use the start file (the installer's `claude.cmd`, or the one in [Using C#Bash](docs/USING.md)), which sets it for
that session alone. (Measured with Claude Code 2.1.316 and again with 2.1.331: the variable wins over PATH. Earlier
versions ignored it: Claude Code issue #94077.)

To go back to PortableGit's bash, remove the variable (or stop using the start file) and restart Claude Code. Building it
yourself, the start file, and tips: [Using C#Bash](docs/USING.md).

## What you get

- **bash itself:** pipelines, redirections, here-documents, `$( )`, arithmetic, indexed and associative arrays,
  functions with bash's scoping, `[[ ]]`, `case`, traps, background jobs, `set -euo pipefail`. Behavior is matched
  against GNU bash 5.1.
- **The everyday tools, built in:** text (`grep`, `sed`, `awk`, `sort`, `cut`, `tr`, `head`, `tail`), files (`ls`,
  `find`, `cp`, `mv`, `rm`, `stat`), and `jq`, `diff`, `xargs`, `date`, `unzip`, `iconv` and more. They stream, so a 2 GiB file or an
  endless pipe is fine.
- **Windows paths both ways:** `/c/Users/you` and `C:/Users/you` both work, and paths come back with forward slashes,
  which a script can safely take apart. A Windows program given `/dev/null` gets `nul`, as under PortableGit's bash.
- **Bytes stay bytes:** data that isn't valid UTF-8 survives variables, `$( )`, pipes and files unchanged.
- **Windows programs' CRLF lines just work:** `grep 'x$'`, `read`, `mapfile`, `$( )`, `sed`, `awk`, `cut`, `sort`,
  `uniq`, `comm`, `nl`, `rev` and `xargs` take a CRLF as the end of a line, so the output of a .NET or other Windows program matches as you'd expect,
  and a line they pass on keeps its CRLF (`sed -i` leaves a CRLF file CRLF).
- **Help that points at the manual:** `help grep` or `grep --help` gives you the GNU manual page for it.
- **An interactive shell too:** line editing, history, tab completion, prompts.
- **`sh` too:** the installer makes `sh.exe` a hard link to `Bash.exe`, as PortableGit ships its own (by hand: copy
  `Bash.exe` to `sh.exe` in the same folder). Scripts that run `sh`, and the programs they start, will find it. It is
  bash, not a strict POSIX `sh`.

Everything, in detail: [Features](docs/FEATURES.md).

## What it won't do

- **Quietly ignore an option it doesn't support.** It hands the call on along
  [the fallback chain](docs/USING.md#the-fallback-chain) (by default your PATH, then WSL) to the real program, if one
  is there, and otherwise says so. Each such request goes into a log in your own profile (nothing is sent anywhere), which is our list of what
  to add next. An option no version of the tool has (a short option that is no ASCII letter or digit, as in `grep -F "- x"`)
  is refused in GNU's words and status, not handed on.
- **A few bash features are missing,** and say so rather than pretend: restricted mode, POSIX mode, programmable
  completion (`complete`), and `>( )`.
- **Windows' own limits still apply:** a program whose path is over 260 characters can't be started, and a file name
  can't end in a dot or a space.

## How it's tested

375 test cases, most of them checked against GNU bash's own output (bash 5.1 under WSL), never against C#Bash's, so a
bug fails a test instead of becoming its expected answer. A battery of 237 probes runs the same commands through both
shells and compares them. Building and testing it yourself, and how the source is laid out: [Developing C#Bash](docs/DEVELOPING.md).

## Thanks

`help` sends you to the GNU Project's manuals, and to man7.org, jqlang.org, sourceware.org and manpages.debian.org for a few more. Thank
you to the GNU Project and the Free Software Foundation for writing those manuals and keeping them open to everyone,
and to the FSF's administrators for their patience when an early version of our link checker went too fast.

## License

[MIT](LICENSE).

## Trademark

C#Bash's installer includes Wombat (`wombat.exe`, with `git.exe` a hard link to it), an independent, git-compatible repository tool. Wombat is not Git®:
Git® is a trademark of the Software Freedom Conservancy (US Registration 4680534), and neither C#Bash nor Wombat is
affiliated with or endorsed by the Git® project. Wherever C#Bash's documentation refers to an executable as `git`, it
means Wombat or a similar git-compatible tool.
