# The installer test: results

One entry for each run of `tools/installer-test.sh`, which each release starts: the published installer, really installed on
clean Windows Server machines at GitHub (`published.sh`), and run there under Microsoft Defender with its live protection on
(`.github/workflows/installer.yml`). The last line of an entry is a run by hand on Windows 10, as a user downloads it.
"NO RESULT YET" is no verdict: GitHub was slow. Newest last.

## hg-1241: PASSED

- 2026-12-25 10:20, https://github.com/Klinkenbecker/csharpBash/actions/runs/51827985801, branch installer-test-trial
- installer built with: InstallGen 0.7.1
- defender (windows-2022): success (nothing of ours was flagged)
- defender (windows-2025): success (nothing of ours was flagged)
- install (windows-2022): success (38 passed, 0 failed)
- install (windows-2025): success (38 passed, 0 failed)
- by hand, Windows 10, a browser download with Defender on: not yet
