# compare3.sh results

Appended by every run of `tests/bench/compare3.sh`. Newest last. Do not edit by hand.

## 2026-10-06 04:06

```
date     : 2026-10-06 04:02:56
C#Bash   : /f/Koliada/Tools/bash/dist/Bash.exe   [dist (deployed)]
           C#Bash build 1.0.0+hg.34ae06dffefa+ 136+
Git Bash : /usr/bin/_bash
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.40.1-microsoft-standard-WSL2
method   : rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = total of 100 launches / 100

benchmark       C#Bash   Git Bash        WSL     vs Git   vs WSL
----------------------------------------------------------------------
loop             0.182      1.610      0.460       8.8x     2.5x
arith            0.270      2.128      0.639       7.9x     2.4x
func             0.226      2.320      0.612      10.3x     2.7x
loop_big         1.366     14.955      3.599      10.9x     2.6x
coreutils        0.091     20.874      0.873     229.4x     9.6x *
pipeline         0.278      0.439      0.165       1.6x     0.6x *
find             0.047      0.181      0.257       3.9x     5.5x *
startup         0.0420     0.0271     0.1351       0.6x     3.2x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', total of 100 consecutive launches / 100.

output agreement:
  loop        = Git Bash, = WSL
  arith       = Git Bash, = WSL
  func        = Git Bash, = WSL
  coreutils   = Git Bash, = WSL
  pipeline    = Git Bash, = WSL
  find        = Git Bash, = WSL
```

## 2026-10-06 04:12

```
date     : 2026-10-06 04:08:08
C#Bash   : dist/Bash.exe.rev127   [--cs (NOT the deployed build)]
           C#Bash build 1.0.0+hg.656eea166672+ 127+
Git Bash : /usr/bin/_bash
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.40.1-microsoft-standard-WSL2
method   : rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = total of 100 launches / 100

benchmark       C#Bash   Git Bash        WSL     vs Git   vs WSL
----------------------------------------------------------------------
loop             0.180      1.604      0.466       8.9x     2.6x
arith            0.264      2.074      0.633       7.9x     2.4x
func             0.224      2.314      0.600      10.3x     2.7x
loop_big         1.375     15.198      3.697      11.1x     2.7x
coreutils        0.081     20.911      0.851     258.2x    10.5x *
pipeline         0.284      0.437      0.152       1.5x     0.5x *
find             0.045      0.175      0.265       3.9x     5.9x *
startup         0.0412     0.0271     0.1310       0.7x     3.2x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', total of 100 consecutive launches / 100.

output agreement:
  loop        = Git Bash, = WSL
  arith       = Git Bash, = WSL
  func        = Git Bash, = WSL
  coreutils   = Git Bash, = WSL
  pipeline    = Git Bash, = WSL
  find        = Git Bash, = WSL
```

## 2026-10-06 19:04

```
date     : 2026-10-06 19:00:15
C#Bash   : /f/Koliada/Tools/bash/dist/Bash.exe   [dist (deployed)]
           C#Bash build 1.0.0+hg.34ae06dffefa+ 136+
Git Bash : F:/Tools/PortableGit/usr/bin/_bash.exe
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.40.1-microsoft-standard-WSL2
method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)
           rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = total of 100 launches / 100

benchmark       C#Bash   Git Bash        WSL     vs Git   vs WSL
----------------------------------------------------------------------
loop             0.163      1.562      0.436       9.6x     2.7x
arith            0.244      2.051      0.606       8.4x     2.5x
func             0.201      2.278      0.572      11.3x     2.8x
loop_big         1.339     14.888      3.478      11.1x     2.6x
coreutils        0.055     13.742      0.845     249.9x    15.4x *
pipeline         0.265      0.310      0.123       1.2x     0.5x *
find             0.020      0.123      0.239       6.1x    11.9x *
startup         0.0152     0.0162     0.1036       1.1x     6.8x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', total of 100 consecutive launches / 100.

output agreement:
  loop        = Git Bash, = WSL
  arith       = Git Bash, = WSL
  func        = Git Bash, = WSL
  coreutils   = Git Bash, = WSL
  pipeline    = Git Bash, = WSL
  find        = Git Bash, = WSL
```

## 2026-10-10 15:21

```
date     : 2026-10-10 15:17:16
C#Bash   : /f/Koliada/Tools/bash/dist/Bash.exe   [dist (deployed)]
           C#Bash build 1.0.0+hg.e6a9a866b65a+ 179+
Git Bash : F:/Tools/PortableGit/usr/bin/_bash.exe
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.40.1-microsoft-standard-WSL2
method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)
           rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = total of 100 launches / 100

benchmark       C#Bash   Git Bash        WSL     vs Git   vs WSL
----------------------------------------------------------------------
loop             0.161      1.496      0.414       9.3x     2.6x
arith            0.244      2.076      0.625       8.5x     2.6x
func             0.213      2.332      0.576      10.9x     2.7x
loop_big         1.405     15.243      3.430      10.8x     2.4x
coreutils        0.057     14.755      0.861     258.9x    15.1x *
pipeline         0.250      0.271      0.122       1.1x     0.5x *
find             0.021      0.125      0.205       6.0x     9.8x *
startup         0.0182     0.0160     0.1130       0.9x     6.2x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', total of 100 consecutive launches / 100.

output agreement:
  loop        = Git Bash, = WSL
  arith       = Git Bash, = WSL
  func        = Git Bash, = WSL
  coreutils   = Git Bash, = WSL
  pipeline    = Git Bash, = WSL
  find        = Git Bash, = WSL
```

## 2026-10-10 15:26

```
date     : 2026-10-10 15:22:14
C#Bash   : /f/Koliada/Tools/bash/dist/Bash.exe.rev156   [--cs (NOT the deployed build)]
           C#Bash build 1.0.0+hg.6e935b12b8c7+ 156+
Git Bash : F:/Tools/PortableGit/usr/bin/_bash.exe
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.40.1-microsoft-standard-WSL2
method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)
           rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = total of 100 launches / 100

benchmark       C#Bash   Git Bash        WSL     vs Git   vs WSL
----------------------------------------------------------------------
loop             0.166      1.507      0.440       9.1x     2.7x
arith            0.239      2.062      0.634       8.6x     2.7x
func             0.220      2.304      0.573      10.5x     2.6x
loop_big         1.377     15.056      3.409      10.9x     2.5x
coreutils        0.058     14.724      0.828     253.9x    14.3x *
pipeline         0.249      0.265      0.121       1.1x     0.5x *
find             0.021      0.125      0.213       6.0x    10.1x *
startup         0.0159     0.0157     0.1133       1.0x     7.1x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', total of 100 consecutive launches / 100.

output agreement:
  loop        = Git Bash, = WSL
  arith       = Git Bash, = WSL
  func        = Git Bash, = WSL
  coreutils   = Git Bash, = WSL
  pipeline    = Git Bash, = WSL
  find        = Git Bash, = WSL
```

## 2026-10-10 15:30

```
date     : 2026-10-10 15:26:48
C#Bash   : /f/Koliada/Tools/bash/dist/Bash.exe   [dist (deployed)]
           C#Bash build 1.0.0+hg.e6a9a866b65a+ 179+
Git Bash : F:/Tools/PortableGit/usr/bin/_bash.exe
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.40.1-microsoft-standard-WSL2
method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)
           rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = total of 100 launches / 100

benchmark       C#Bash   Git Bash        WSL     vs Git   vs WSL
----------------------------------------------------------------------
loop             0.158      1.480      0.421       9.4x     2.7x
arith            0.239      2.050      0.621       8.6x     2.6x
func             0.204      2.289      0.572      11.2x     2.8x
loop_big         1.367     14.956      3.392      10.9x     2.5x
coreutils        0.056     14.579      0.827     260.3x    14.8x *
pipeline         0.242      0.259      0.118       1.1x     0.5x *
find             0.021      0.123      0.210       5.9x    10.0x *
startup         0.0160     0.0157     0.1098       1.0x     6.9x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', total of 100 consecutive launches / 100.

output agreement:
  loop        = Git Bash, = WSL
  arith       = Git Bash, = WSL
  func        = Git Bash, = WSL
  coreutils   = Git Bash, = WSL
  pipeline    = Git Bash, = WSL
  find        = Git Bash, = WSL
```

## 2026-10-10 15:35

```
date     : 2026-10-10 15:31:05
C#Bash   : /f/Koliada/Tools/bash/dist/Bash.exe.rev156   [--cs (NOT the deployed build)]
           C#Bash build 1.0.0+hg.6e935b12b8c7+ 156+
Git Bash : F:/Tools/PortableGit/usr/bin/_bash.exe
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.40.1-microsoft-standard-WSL2
method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)
           rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = total of 100 launches / 100

benchmark       C#Bash   Git Bash        WSL     vs Git   vs WSL
----------------------------------------------------------------------
loop             0.153      1.472      0.411       9.6x     2.7x
arith            0.235      2.051      0.622       8.7x     2.6x
func             0.213      2.284      0.572      10.7x     2.7x
loop_big         1.361     14.930      3.398      11.0x     2.5x
coreutils        0.055     14.425      0.827     262.3x    15.0x *
pipeline         0.247      0.259      0.128       1.0x     0.5x *
find             0.021      0.122      0.214       5.8x    10.2x *
startup         0.0148     0.0158     0.1077       1.1x     7.3x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', total of 100 consecutive launches / 100.

output agreement:
  loop        = Git Bash, = WSL
  arith       = Git Bash, = WSL
  func        = Git Bash, = WSL
  coreutils   = Git Bash, = WSL
  pipeline    = Git Bash, = WSL
  find        = Git Bash, = WSL
```

## 2026-10-11 07:38

```
date     : 2026-10-11 07:32:34
C#Bash   : /f/TEMP/claude/F--Koliada-Tools-bash/e37e3586-0995-41b9-b101-9058f7fb5189/scratchpad/aot200/Bash.exe   [--cs (NOT the deployed build)]
           C#Bash build 1.0.0
Git Bash : F:/Tools/PortableGit/usr/bin/_bash.exe
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.40.1-microsoft-standard-WSL2
method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)
           rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = median of 5 samples, each total of 100 launches / 100

benchmark       C#Bash   Git Bash        WSL     vs Git   vs WSL
----------------------------------------------------------------------
loop             0.165      1.512      0.418       9.2x     2.5x
arith            0.258      2.098      0.630       8.1x     2.4x
func             0.222      2.343      0.595      10.6x     2.7x
loop_big         1.441     15.267      3.483      10.6x     2.4x
coreutils        0.060     15.586      0.945     259.8x    15.8x *
pipeline         0.250      0.312      0.150       1.2x     0.6x *
find             0.021      0.122      0.208       5.8x     9.9x *
startup         0.0164     0.0165     0.1248       1.0x     7.6x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', median of 5 samples, each the total of 100 consecutive launches / 100.

output agreement:
  loop        = Git Bash, = WSL
  arith       = Git Bash, = WSL
  func        = Git Bash, = WSL
  coreutils   = Git Bash, = WSL
  pipeline    = Git Bash, = WSL
  find        = Git Bash, = WSL
```

## 2026-10-11 07:43

```
date     : 2026-10-11 07:38:21
C#Bash   : /f/TEMP/claude/F--Koliada-Tools-bash/e37e3586-0995-41b9-b101-9058f7fb5189/scratchpad/aot204/Bash.exe   [--cs (NOT the deployed build)]
           C#Bash build 1.0.0+hg.c0e44d8209ca 204
Git Bash : F:/Tools/PortableGit/usr/bin/_bash.exe
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.40.1-microsoft-standard-WSL2
method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)
           rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = median of 5 samples, each total of 100 launches / 100

benchmark       C#Bash   Git Bash        WSL     vs Git   vs WSL
----------------------------------------------------------------------
loop             0.157      1.486      0.427       9.5x     2.7x
arith            0.254      2.089      0.628       8.2x     2.5x
func             0.210      2.314      0.595      11.0x     2.8x
loop_big         1.421     15.642      3.414      11.0x     2.4x
coreutils        0.059     16.041      0.851     271.9x    14.4x *
pipeline         0.253      0.279      0.117       1.1x     0.5x *
find             0.023      0.124      0.219       5.4x     9.5x *
startup         0.0166     0.0171     0.1186       1.0x     7.1x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', median of 5 samples, each the total of 100 consecutive launches / 100.

output agreement:
  loop        = Git Bash, = WSL
  arith       = Git Bash, = WSL
  func        = Git Bash, = WSL
  coreutils   = Git Bash, = WSL
  pipeline    = Git Bash, = WSL
  find        = Git Bash, = WSL
```

## 2026-10-11 08:33

```
date     : 2026-10-11 08:27:48
C#Bash   : /f/Koliada/Tools/bash/dist/Bash.exe   [dist (deployed)]
           C#Bash build 1.0.0+hg.4fa037d780c8 209
Git Bash : F:/Tools/PortableGit/usr/bin/_bash.exe
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.40.1-microsoft-standard-WSL2
method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)
           rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = median of 5 samples, each total of 100 launches / 100

benchmark       C#Bash   Git Bash        WSL     vs Git   vs WSL
----------------------------------------------------------------------
loop             0.162      1.493      0.422       9.2x     2.6x
arith            0.243      2.051      0.618       8.4x     2.5x
func             0.210      2.293      0.573      10.9x     2.7x
loop_big         1.406     14.926      3.419      10.6x     2.4x
coreutils        0.059     14.956      0.857     253.5x    14.5x *
pipeline         0.245      0.267      0.122       1.1x     0.5x *
find             0.021      0.122      0.214       5.8x    10.2x *
startup         0.0153     0.0159     0.1100       1.0x     7.2x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', median of 5 samples, each the total of 100 consecutive launches / 100.

output agreement:
  loop        = Git Bash, = WSL
  arith       = Git Bash, = WSL
  func        = Git Bash, = WSL
  coreutils   = Git Bash, = WSL
  pipeline    = Git Bash, = WSL
  find        = Git Bash, = WSL
```

## 2026-10-11 11:07

```
date     : 2026-10-11 11:02:22
C#Bash   : /f/Koliada/Tools/bash/dist/Bash.exe   [dist (deployed)]
           C#Bash build 1.0.0+hg.40a4296afbd6 213
Git Bash : F:/Tools/PortableGit/usr/bin/_bash.exe
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.40.1-microsoft-standard-WSL2
method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)
           rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = median of 5 samples, each total of 100 launches / 100

benchmark       C#Bash   Git Bash        WSL     vs Git   vs WSL
----------------------------------------------------------------------
loop             0.166      1.530      0.436       9.2x     2.6x
arith            0.249      2.084      0.616       8.4x     2.5x
func             0.217      2.331      0.595      10.7x     2.7x
loop_big         1.439     15.111      3.442      10.5x     2.4x
coreutils        0.058     15.985      0.909     275.6x    15.7x *
pipeline         0.250      0.283      0.135       1.1x     0.5x *
find             0.021      0.124      0.221       5.9x    10.5x *
startup         0.0162     0.0169     0.1162       1.0x     7.2x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', median of 5 samples, each the total of 100 consecutive launches / 100.

output agreement:
  loop        = Git Bash, = WSL
  arith       = Git Bash, = WSL
  func        = Git Bash, = WSL
  coreutils   = Git Bash, = WSL
  pipeline    = Git Bash, = WSL
  find        = Git Bash, = WSL
```

## 2026-10-11 17:11

```
date     : 2026-10-11 17:05:43
C#Bash   : /f/TEMP/claude/F--Koliada-Tools-bash/e37e3586-0995-41b9-b101-9058f7fb5189/scratchpad/aottraps/Bash.exe   [--cs (NOT the deployed build)]
           C#Bash build 1.0.0+hg.3b0898199c10+ 216+
Git Bash : F:/Tools/PortableGit/usr/bin/_bash.exe
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.40.1-microsoft-standard-WSL2
method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)
           rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = median of 5 samples, each total of 100 launches / 100

benchmark       C#Bash   Git Bash        WSL     vs Git   vs WSL
----------------------------------------------------------------------
loop             0.163      1.500      0.427       9.2x     2.6x
arith            0.248      2.069      0.619       8.3x     2.5x
func             0.218      2.330      0.587      10.7x     2.7x
loop_big         1.421     15.275      3.419      10.7x     2.4x
coreutils        0.058     15.704      0.830     270.8x    14.3x *
pipeline         0.248      0.270      0.134       1.1x     0.5x *
find             0.022      0.125      0.208       5.7x     9.5x *
startup         0.0161     0.0161     0.1122       1.0x     7.0x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', median of 5 samples, each the total of 100 consecutive launches / 100.

output agreement:
  loop        = Git Bash, = WSL
  arith       = Git Bash, = WSL
  func        = Git Bash, = WSL
  coreutils   = Git Bash, = WSL
  pipeline    = Git Bash, = WSL
  find        = Git Bash, = WSL
```

## 2026-10-11 17:16

```
date     : 2026-10-11 17:11:06
C#Bash   : /f/Koliada/Tools/bash/dist/Bash.exe   [--cs (NOT the deployed build)]
           C#Bash build 1.0.0+hg.40a4296afbd6 213
Git Bash : F:/Tools/PortableGit/usr/bin/_bash.exe
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.40.1-microsoft-standard-WSL2
method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)
           rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = median of 5 samples, each total of 100 launches / 100

benchmark       C#Bash   Git Bash        WSL     vs Git   vs WSL
----------------------------------------------------------------------
loop             0.164      1.489      0.427       9.1x     2.6x
arith            0.246      2.058      0.614       8.4x     2.5x
func             0.212      2.319      0.575      10.9x     2.7x
loop_big         1.434     14.997      3.387      10.5x     2.4x
coreutils        0.056     15.851      0.823     283.1x    14.7x *
pipeline         0.246      0.280      0.115       1.1x     0.5x *
find             0.021      0.126      0.225       6.0x    10.7x *
startup         0.0158     0.0165     0.1120       1.0x     7.1x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', median of 5 samples, each the total of 100 consecutive launches / 100.

output agreement:
  loop        = Git Bash, = WSL
  arith       = Git Bash, = WSL
  func        = Git Bash, = WSL
  coreutils   = Git Bash, = WSL
  pipeline    = Git Bash, = WSL
  find        = Git Bash, = WSL
```

## 2026-10-12 07:00

```
date     : 2026-10-12 06:54:48
C#Bash   : /f/TEMP/claude/F--Koliada-Tools-bash/e37e3586-0995-41b9-b101-9058f7fb5189/scratchpad/aot229/Bash.exe   [--cs (NOT the deployed build)]
           C#Bash build 1.0.0+hg.1eb31ba5124d 229
Git Bash : F:/Tools/PortableGit/usr/bin/_bash.exe
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.40.1-microsoft-standard-WSL2
method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)
           rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = median of 5 samples, each total of 100 launches / 100

benchmark       C#Bash   Git Bash        WSL     vs Git   vs WSL
----------------------------------------------------------------------
loop             0.166      1.517      0.427       9.1x     2.6x
arith            0.255      2.080      0.645       8.2x     2.5x
func             0.230      2.334      0.587      10.1x     2.6x
loop_big         1.459     19.193      3.447      13.2x     2.4x
coreutils        0.063     16.426      0.850     260.7x    13.5x *
pipeline         0.248      0.286      0.117       1.2x     0.5x *
find             0.023      0.131      0.221       5.7x     9.6x *
startup         0.0161     0.0166     0.1151       1.0x     7.1x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', median of 5 samples, each the total of 100 consecutive launches / 100.

output agreement:
  loop        = Git Bash, = WSL
  arith       = Git Bash, = WSL
  func        = Git Bash, = WSL
  coreutils   = Git Bash, = WSL
  pipeline    = Git Bash, = WSL
  find        = Git Bash, = WSL
```

## 2026-10-12 07:06

```
date     : 2026-10-12 07:00:37
C#Bash   : /f/Koliada/Tools/bash/dist/Bash.exe   [--cs (NOT the deployed build)]
           C#Bash build 1.0.0+hg.64cd033c7de6 217
Git Bash : F:/Tools/PortableGit/usr/bin/_bash.exe
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.40.1-microsoft-standard-WSL2
method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)
           rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = median of 5 samples, each total of 100 launches / 100

benchmark       C#Bash   Git Bash        WSL     vs Git   vs WSL
----------------------------------------------------------------------
loop             0.167      1.490      0.442       8.9x     2.6x
arith            0.244      2.056      0.629       8.4x     2.6x
func             0.213      2.287      0.590      10.7x     2.8x
loop_big         1.420     18.918      3.439      13.3x     2.4x
coreutils        0.060     16.341      0.827     272.4x    13.8x *
pipeline         0.251      0.292      0.130       1.2x     0.5x *
find             0.022      0.127      0.227       5.8x    10.3x *
startup         0.0163     0.0167     0.1160       1.0x     7.1x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', median of 5 samples, each the total of 100 consecutive launches / 100.

output agreement:
  loop        = Git Bash, = WSL
  arith       = Git Bash, = WSL
  func        = Git Bash, = WSL
  coreutils   = Git Bash, = WSL
  pipeline    = Git Bash, = WSL
  find        = Git Bash, = WSL
```

## 2026-10-12 07:30

```
date     : 2026-10-12 07:23:00
C#Bash   : /f/Koliada/Tools/bash/tests/bench/aot/Bash.exe   [--build: rev 231, NOT deployed]
           C#Bash build 1.0.0+hg.2b6bfa4df96c 231
deployed : /f/Koliada/Tools/bash/dist/Bash.exe   [timed in alternating rounds with the build]
           C#Bash build 1.0.0+hg.64cd033c7de6 217
Git Bash : F:/Tools/PortableGit/usr/bin/_bash.exe
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.40.1-microsoft-standard-WSL2
method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)
           rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = median of 5 samples, each total of 100 launches / 100

benchmark        build   deployed   change   Git Bash        WSL     vs Git   vs WSL
----------------------------------------------------------------------------------------
loop             0.159      0.163    -2.5%      1.510      0.432       9.5x     2.7x
arith            0.248      0.245    +1.2%      2.119      0.696       8.5x     2.8x
func             0.229      0.230    -0.4%      2.331      0.609      10.2x     2.7x
loop_big         1.404      1.437    -2.3%     15.129      3.398      10.8x     2.4x
coreutils        0.058      0.059    -1.7%     16.727      0.873     288.4x    15.1x *
pipeline         0.253      0.251    +0.8%      0.280      0.124       1.1x     0.5x *
find             0.023      0.022    +4.5%      0.128      0.225       5.6x     9.8x *
startup         0.0163     0.0165    -1.2%     0.0171     0.1335       1.0x     8.2x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', median of 5 samples, each the total of 100 consecutive launches / 100.

output agreement:
  loop        = Git Bash, = deployed, = WSL
  arith       = Git Bash, = deployed, = WSL
  func        = Git Bash, = deployed, = WSL
  coreutils   = Git Bash, = deployed, = WSL
  pipeline    = Git Bash, = deployed, = WSL
  find        = Git Bash, = deployed, = WSL
```

## 2026-10-12 07:46

```
date     : 2026-10-12 07:41:07
C#Bash   : /f/Koliada/Tools/bash/dist/Bash.exe   [dist (deployed)]
           C#Bash build 1.0.0+hg.2a0678c462c5 233
Git Bash : F:/Tools/PortableGit/usr/bin/_bash.exe
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.40.1-microsoft-standard-WSL2
method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)
           rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = median of 5 samples, each total of 100 launches / 100

benchmark       C#Bash   Git Bash        WSL     vs Git   vs WSL
----------------------------------------------------------------------
loop             0.169      1.537      0.426       9.1x     2.5x
arith            0.254      2.082      0.642       8.2x     2.5x
func             0.221      2.393      0.588      10.8x     2.7x
loop_big         1.425     15.165      3.469      10.6x     2.4x
coreutils        0.058     15.962      0.821     275.2x    14.2x *
pipeline         0.254      0.274      0.125       1.1x     0.5x *
find             0.023      0.126      0.209       5.5x     9.1x *
startup         0.0158     0.0165     0.1150       1.0x     7.3x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', median of 5 samples, each the total of 100 consecutive launches / 100.

output agreement:
  loop        = Git Bash, = WSL
  arith       = Git Bash, = WSL
  func        = Git Bash, = WSL
  coreutils   = Git Bash, = WSL
  pipeline    = Git Bash, = WSL
  find        = Git Bash, = WSL
```

## 2026-10-12 10:16

```
date     : 2026-10-12 10:09:38
C#Bash   : /f/Koliada/Tools/bash/tests/bench/aot/Bash.exe   [--build: rev 242, NOT deployed]
           C#Bash build 1.0.0+hg.9cd123e6db0a 242
deployed : /f/Koliada/Tools/bash/dist/Bash.exe   [timed in alternating rounds with the build]
           C#Bash build 1.0.0+hg.2a0678c462c5 233
Git Bash : F:/Tools/PortableGit/usr/bin/_bash.exe
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.40.1-microsoft-standard-WSL2
method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)
           rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = median of 5 samples, each total of 100 launches / 100

benchmark        build   deployed   change   Git Bash        WSL     vs Git   vs WSL
----------------------------------------------------------------------------------------
loop             0.161      0.157    +2.5%      1.470      0.421       9.1x     2.6x
arith            0.242      0.245    -1.2%      2.048      0.619       8.5x     2.6x
func             0.212      0.214    -0.9%      2.279      0.603      10.8x     2.8x
loop_big         1.387      1.390    -0.2%     14.841      3.354      10.7x     2.4x
coreutils        0.057      0.059    -3.4%     15.830      0.820     277.7x    14.4x *
pipeline         0.245      0.246    -0.4%      0.285      0.128       1.2x     0.5x *
find             0.022      0.021    +4.8%      0.124      0.208       5.6x     9.5x *
startup         0.0158     0.0154    +2.6%     0.0164     0.1132       1.0x     7.2x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', median of 5 samples, each the total of 100 consecutive launches / 100.

output agreement:
  loop        = Git Bash, = deployed, = WSL
  arith       = Git Bash, = deployed, = WSL
  func        = Git Bash, = deployed, = WSL
  coreutils   = Git Bash, = deployed, = WSL
  pipeline    = Git Bash, = deployed, = WSL
  find        = Git Bash, = deployed, = WSL
```

## 2026-10-12 11:31

```
date     : 2026-10-12 11:24:42
C#Bash   : /f/Koliada/Tools/bash/tests/bench/aot/Bash.exe   [--build: rev 247, NOT deployed]
           C#Bash build 1.0.0+hg.e77806c9c24c 247
deployed : /f/Koliada/Tools/bash/dist/Bash.exe   [timed in alternating rounds with the build]
           C#Bash build 1.0.0+hg.2a0678c462c5 233
Git Bash : F:/Tools/PortableGit/usr/bin/_bash.exe
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.40.1-microsoft-standard-WSL2
method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)
           rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = median of 5 samples, each total of 100 launches / 100

benchmark        build   deployed   change   Git Bash        WSL     vs Git   vs WSL
----------------------------------------------------------------------------------------
loop             0.160      0.161    -0.6%      1.473      0.429       9.2x     2.7x
arith            0.242      0.246    -1.6%      2.054      0.637       8.5x     2.6x
func             0.222      0.216    +2.8%      2.285      0.606      10.3x     2.7x
loop_big         1.392      1.391    +0.1%     18.942      3.439      13.6x     2.5x
coreutils        0.063      0.057   +10.5%     15.849      0.839     251.6x    13.3x *
pipeline         0.248      0.248    +0.0%      0.299      0.125       1.2x     0.5x *
find             0.022      0.021    +4.8%      0.127      0.224       5.8x    10.2x *
startup         0.0162     0.0160    +1.2%     0.0170     0.1132       1.0x     7.0x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', median of 5 samples, each the total of 100 consecutive launches / 100.

output agreement:
  loop        = Git Bash, = deployed, = WSL
  arith       = Git Bash, = deployed, = WSL
  func        = Git Bash, = deployed, = WSL
  coreutils   = Git Bash, = deployed, = WSL
  pipeline    = Git Bash, = deployed, = WSL
  find        = Git Bash, = deployed, = WSL
```

## 2026-10-12 11:48

```
date     : 2026-10-12 11:41:15
C#Bash   : /f/Koliada/Tools/bash/tests/bench/aot/Bash.exe   [--build: rev 249, NOT deployed]
           C#Bash build 1.0.0+hg.17746812a69a 249
deployed : /f/Koliada/Tools/bash/dist/Bash.exe   [timed in alternating rounds with the build]
           C#Bash build 1.0.0+hg.2a0678c462c5 233
Git Bash : F:/Tools/PortableGit/usr/bin/_bash.exe
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.40.1-microsoft-standard-WSL2
method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)
           rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = median of 5 samples, each total of 100 launches / 100

benchmark        build   deployed   change   Git Bash        WSL     vs Git   vs WSL
----------------------------------------------------------------------------------------
loop             0.166      0.161    +3.1%      1.502      0.434       9.0x     2.6x
arith            0.247      0.251    -1.6%      2.062      0.650       8.3x     2.6x
func             0.224      0.215    +4.2%      2.332      0.574      10.4x     2.6x
loop_big         1.420      1.406    +1.0%     15.174      3.489      10.7x     2.5x
coreutils        0.060      0.057    +5.3%     15.988      0.830     266.5x    13.8x *
pipeline         0.248      0.250    -0.8%      0.294      0.121       1.2x     0.5x *
find             0.023      0.023    +0.0%      0.139      0.239       6.0x    10.4x *
startup         0.0171     0.0170    +0.6%     0.0173     0.1144       1.0x     6.7x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', median of 5 samples, each the total of 100 consecutive launches / 100.

output agreement:
  loop        = Git Bash, = deployed, = WSL
  arith       = Git Bash, = deployed, = WSL
  func        = Git Bash, = deployed, = WSL
  coreutils   = Git Bash, = deployed, = WSL
  pipeline    = Git Bash, = deployed, = WSL
  find        = Git Bash, = deployed, = WSL
```

## 2026-10-13 07:47

```
date     : 2026-10-13 07:41:41
C#Bash   : /f/Koliada/Tools/bash/dist/Bash.exe   [dist (deployed)]
           C#Bash build 1.0.0+hg.099fd70fc65b 257
Git Bash : F:/Tools/PortableGit/usr/bin/_bash.exe
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.40.1-microsoft-standard-WSL2
method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)
           rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = median of 5 samples, each total of 100 launches / 100

benchmark       C#Bash   Git Bash        WSL     vs Git   vs WSL
----------------------------------------------------------------------
loop             0.169      1.515      0.452       9.0x     2.7x
arith            0.249      2.083      0.634       8.4x     2.5x
func             0.215      2.307      0.591      10.7x     2.7x
loop_big         1.398     15.034      3.425      10.8x     2.4x
coreutils        0.061     16.696      0.834     273.7x    13.7x *
pipeline         0.246      0.304      0.132       1.2x     0.5x *
find             0.022      0.128      0.209       5.8x     9.5x *
startup         0.0166     0.0172     0.1171       1.0x     7.1x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', median of 5 samples, each the total of 100 consecutive launches / 100.

output agreement:
  loop        = Git Bash, = WSL
  arith       = Git Bash, = WSL
  func        = Git Bash, = WSL
  coreutils   = Git Bash, = WSL
  pipeline    = Git Bash, = WSL
  find        = Git Bash, = WSL
```

## 2026-10-16 05:46

```
date     : 2026-10-16 05:40:15
C#Bash   : /f/Koliada/Tools/bash/dist/Bash.exe   [dist (deployed)]
           C#Bash build 1.0.0+hg.a160167e4eb9 266
Git Bash : F:/Tools/PortableGit/usr/bin/_bash.exe
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.40.1-microsoft-standard-WSL2
method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)
           rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = median of 5 samples, each total of 100 launches / 100

benchmark       C#Bash   Git Bash        WSL     vs Git   vs WSL
----------------------------------------------------------------------
loop             0.171      1.546      0.478       9.0x     2.8x
arith            0.250      2.111      0.662       8.4x     2.6x
func             0.220      2.338      0.623      10.6x     2.8x
loop_big         1.403     15.352      3.523      10.9x     2.5x
coreutils        0.062     19.451      0.868     313.7x    14.0x *
pipeline         0.254      0.355      0.138       1.4x     0.5x *
find             0.024      0.137      0.234       5.7x     9.8x *
startup         0.0181     0.0188     0.1330       1.0x     7.3x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', median of 5 samples, each the total of 100 consecutive launches / 100.

output agreement:
  loop        = Git Bash, = WSL
  arith       = Git Bash, = WSL
  func        = Git Bash, = WSL
  coreutils   = Git Bash, = WSL
  pipeline    = Git Bash, = WSL
  find        = Git Bash, = WSL
```

## 2026-10-16 12:12

```
date     : 2026-10-16 12:05:02
C#Bash   : /f/Koliada/Tools/bash/tests/bench/aot/Bash.exe   [--build: rev 277, NOT deployed]
           C#Bash build 1.0.0+hg.5b31237b2b44 277
deployed : /f/Koliada/Tools/bash/dist/Bash.exe   [timed in alternating rounds with the build]
           C#Bash build 1.0.0+hg.a160167e4eb9 266
Git Bash : F:/Tools/PortableGit/usr/bin/_bash.exe
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.40.1-microsoft-standard-WSL2
method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)
           rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = median of 5 samples, each total of 100 launches / 100

benchmark        build   deployed   change   Git Bash        WSL     vs Git   vs WSL
----------------------------------------------------------------------------------------
loop             0.169      0.159    +6.3%      1.526      0.450       9.0x     2.7x
arith            0.256      0.250    +2.4%      2.123      0.666       8.3x     2.6x
func             0.226      0.225    +0.4%      2.383      0.589      10.5x     2.6x
loop_big         1.464      1.410    +3.8%     19.359      3.545      13.2x     2.4x
coreutils        0.064      0.065    -1.5%     19.453      0.861     304.0x    13.5x *
pipeline         0.257      0.250    +2.8%      0.368      0.149       1.4x     0.6x *
find             0.023      0.024    -4.2%      0.138      0.230       6.0x    10.0x *
startup         0.0181     0.0185    -2.2%     0.0188     0.1357       1.0x     7.5x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', median of 5 samples, each the total of 100 consecutive launches / 100.

output agreement:
  loop        = Git Bash, = deployed, = WSL
  arith       = Git Bash, = deployed, = WSL
  func        = Git Bash, = deployed, = WSL
  coreutils   = Git Bash, = deployed, = WSL
  pipeline    = Git Bash, = deployed, = WSL
  find        = Git Bash, = deployed, = WSL
```

## 2026-10-16 18:19

```
date     : 2026-10-16 18:13:03
C#Bash   : /f/Koliada/Tools/bash/dist/Bash.exe   [dist (deployed)]
           C#Bash build 1.0.0+hg.0cc3c25dbada 286
Git Bash : F:/Tools/PortableGit/usr/bin/_bash.exe
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.40.1-microsoft-standard-WSL2
method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)
           rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = median of 5 samples, each total of 100 launches / 100

benchmark       C#Bash   Git Bash        WSL     vs Git   vs WSL
----------------------------------------------------------------------
loop             0.169      1.583      0.448       9.4x     2.7x
arith            0.251      2.104      0.641       8.4x     2.6x
func             0.217      2.362      0.608      10.9x     2.8x
loop_big         1.415     15.193      3.528      10.7x     2.5x
coreutils        0.063     20.111      0.851     319.2x    13.5x *
pipeline         0.264      0.363      0.140       1.4x     0.5x *
find             0.023      0.135      0.225       5.9x     9.8x *
startup         0.0193     0.0190     0.1325       1.0x     6.9x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', median of 5 samples, each the total of 100 consecutive launches / 100.

output agreement:
  loop        = Git Bash, = WSL
  arith       = Git Bash, = WSL
  func        = Git Bash, = WSL
  coreutils   = Git Bash, = WSL
  pipeline    = Git Bash, = WSL
  find        = Git Bash, = WSL
```

## 2026-10-18 07:18

```
date     : 2026-10-18 07:13:05
C#Bash   : /f/Koliada/Tools/bash/dist/Bash.exe   [dist (deployed)]
           C#Bash build 1.0.0+hg.32784b3827fd 316
Git Bash : F:/Tools/PortableGit/usr/bin/_bash.exe
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.40.1-microsoft-standard-WSL2
method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)
           rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = median of 5 samples, each total of 100 launches / 100

benchmark       C#Bash   Git Bash        WSL     vs Git   vs WSL
----------------------------------------------------------------------
loop             0.185      1.561      0.446       8.4x     2.4x
arith            0.254      2.148      0.646       8.5x     2.5x
func             0.229      2.391      0.597      10.4x     2.6x
loop_big         1.491     15.658      3.585      10.5x     2.4x
coreutils        0.066     15.219      0.914     230.6x    13.8x *
pipeline         0.266      0.286      0.122       1.1x     0.5x *
find             0.024      0.136      0.236       5.7x     9.8x *
startup         0.0183     0.0164     0.1114       0.9x     6.1x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', median of 5 samples, each the total of 100 consecutive launches / 100.

output agreement:
  loop        = Git Bash, = WSL
  arith       = Git Bash, = WSL
  func        = Git Bash, = WSL
  coreutils   = Git Bash, = WSL
  pipeline    = Git Bash, = WSL
  find        = Git Bash, = WSL
```

## 2026-10-18 07:46

```
date     : 2026-10-18 07:40:53
C#Bash   : dist/Bash.exe.rev286   [--cs (NOT the deployed build)]
           C#Bash build 1.0.0+hg.0cc3c25dbada 286
Git Bash : F:/Tools/PortableGit/usr/bin/_bash.exe
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.40.1-microsoft-standard-WSL2
method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)
           rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = median of 5 samples, each total of 100 launches / 100

benchmark       C#Bash   Git Bash        WSL     vs Git   vs WSL
----------------------------------------------------------------------
loop             0.160      1.522      0.430       9.5x     2.7x
arith            0.246      2.101      0.631       8.5x     2.6x
func             0.213      2.340      0.587      11.0x     2.8x
loop_big         1.411     15.166      3.523      10.7x     2.5x
coreutils        0.058     13.709      0.851     236.4x    14.7x *
pipeline         0.246      0.261      0.129       1.1x     0.5x *
find             0.021      0.122      0.203       5.8x     9.7x *
startup         0.0141     0.0152     0.1124       1.1x     8.0x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', median of 5 samples, each the total of 100 consecutive launches / 100.

output agreement:
  loop        = Git Bash, = WSL
  arith       = Git Bash, = WSL
  func        = Git Bash, = WSL
  coreutils   = Git Bash, = WSL
  pipeline    = Git Bash, = WSL
  find        = Git Bash, = WSL
```

## 2026-10-18 07:51

```
date     : 2026-10-18 07:46:38
C#Bash   : dist/Bash.exe.rev302   [--cs (NOT the deployed build)]
           C#Bash build 1.0.0+hg.c815b7a0b05c 302
Git Bash : F:/Tools/PortableGit/usr/bin/_bash.exe
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.40.1-microsoft-standard-WSL2
method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)
           rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = median of 5 samples, each total of 100 launches / 100

benchmark       C#Bash   Git Bash        WSL     vs Git   vs WSL
----------------------------------------------------------------------
loop             0.162      1.535      0.421       9.5x     2.6x
arith            0.248      2.087      0.642       8.4x     2.6x
func             0.213      2.342      0.585      11.0x     2.7x
loop_big         1.408     15.298      3.482      10.9x     2.5x
coreutils        0.060     14.037      0.819     234.0x    13.7x *
pipeline         0.259      0.300      0.130       1.2x     0.5x *
find             0.020      0.121      0.219       6.0x    10.9x *
startup         0.0143     0.0149     0.1153       1.0x     8.1x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', median of 5 samples, each the total of 100 consecutive launches / 100.

output agreement:
  loop        = Git Bash, = WSL
  arith       = Git Bash, = WSL
  func        = Git Bash, = WSL
  coreutils   = Git Bash, = WSL
  pipeline    = Git Bash, = WSL
  find        = Git Bash, = WSL
```

## 2026-10-18 07:57

```
date     : 2026-10-18 07:51:54
C#Bash   : dist/Bash.exe.rev296   [--cs (NOT the deployed build)]
           C#Bash build 1.0.0+hg.82d59ea69d63 296
Git Bash : F:/Tools/PortableGit/usr/bin/_bash.exe
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.40.1-microsoft-standard-WSL2
method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)
           rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = median of 5 samples, each total of 100 launches / 100

benchmark       C#Bash   Git Bash        WSL     vs Git   vs WSL
----------------------------------------------------------------------
loop             0.160      1.515      0.434       9.5x     2.7x
arith            0.244      2.106      0.634       8.6x     2.6x
func             0.214      2.351      0.589      11.0x     2.8x
loop_big         1.428     15.397      3.568      10.8x     2.5x
coreutils        0.065     13.897      0.878     213.8x    13.5x *
pipeline         0.252      0.265      0.132       1.1x     0.5x *
find             0.020      0.122      0.214       6.1x    10.7x *
startup         0.0141     0.0155     0.1119       1.1x     7.9x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', median of 5 samples, each the total of 100 consecutive launches / 100.

output agreement:
  loop        = Git Bash, = WSL
  arith       = Git Bash, = WSL
  func        = Git Bash, = WSL
  coreutils   = Git Bash, = WSL
  pipeline    = Git Bash, = WSL
  find        = Git Bash, = WSL
```

## 2026-10-18 08:02

```
date     : 2026-10-18 07:57:11
C#Bash   : /f/Koliada/Tools/bash/dist/Bash.exe   [dist (deployed)]
           C#Bash build 1.0.0+hg.32784b3827fd 316
Git Bash : F:/Tools/PortableGit/usr/bin/_bash.exe
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.40.1-microsoft-standard-WSL2
method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)
           rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = median of 5 samples, each total of 100 launches / 100

benchmark       C#Bash   Git Bash        WSL     vs Git   vs WSL
----------------------------------------------------------------------
loop             0.155      1.506      0.435       9.7x     2.8x
arith            0.240      2.104      0.632       8.8x     2.6x
func             0.212      2.357      0.589      11.1x     2.8x
loop_big         1.414     15.371      3.460      10.9x     2.4x
coreutils        0.057     13.546      0.837     237.6x    14.7x *
pipeline         0.242      0.248      0.140       1.0x     0.6x *
find             0.020      0.119      0.224       5.9x    11.2x *
startup         0.0144     0.0149     0.1128       1.0x     7.8x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', median of 5 samples, each the total of 100 consecutive launches / 100.

output agreement:
  loop        = Git Bash, = WSL
  arith       = Git Bash, = WSL
  func        = Git Bash, = WSL
  coreutils   = Git Bash, = WSL
  pipeline    = Git Bash, = WSL
  find        = Git Bash, = WSL
```

## 2026-10-18 09:20

```
date     : 2026-10-18 09:15:43
C#Bash   : /f/Koliada/Tools/bash/dist/Bash.exe   [dist (deployed)]
           C#Bash build 1.0.0+hg.8ae72c3b647d 320
Git Bash : F:/Tools/PortableGit/usr/bin/_bash.exe
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.40.1-microsoft-standard-WSL2
method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)
           rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = median of 5 samples, each total of 100 launches / 100

benchmark       C#Bash   Git Bash        WSL     vs Git   vs WSL
----------------------------------------------------------------------
loop             0.158      1.547      0.440       9.8x     2.8x
arith            0.242      2.098      0.629       8.7x     2.6x
func             0.212      2.324      0.571      11.0x     2.7x
loop_big         1.410     15.204      3.494      10.8x     2.5x
coreutils        0.056     13.448      0.848     240.1x    15.1x *
pipeline         0.244      0.220      0.116       0.9x     0.5x *
find             0.018      0.117      0.227       6.5x    12.6x *
startup         0.0095     0.0148     0.1108       1.6x    11.7x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', median of 5 samples, each the total of 100 consecutive launches / 100.

output agreement:
  loop        = Git Bash, = WSL
  arith       = Git Bash, = WSL
  func        = Git Bash, = WSL
  coreutils   = Git Bash, = WSL
  pipeline    = Git Bash, = WSL
  find        = Git Bash, = WSL
```

## 2026-10-18 09:26

```
date     : 2026-10-18 09:21:28
C#Bash   : F:/TEMP/claude/F--Koliada-Tools-bash/a6218fb2-86a7-48c3-bedd-2cb7a1a89778/scratchpad/rev316/Bash.exe   [--cs (NOT the deployed build)]
           C#Bash build 1.0.0+hg.32784b3827fd 316
Git Bash : F:/Tools/PortableGit/usr/bin/_bash.exe
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.40.1-microsoft-standard-WSL2
method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)
           rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = median of 5 samples, each total of 100 launches / 100

benchmark       C#Bash   Git Bash        WSL     vs Git   vs WSL
----------------------------------------------------------------------
loop             0.157      1.522      0.424       9.7x     2.7x
arith            0.241      2.083      0.628       8.6x     2.6x
func             0.213      2.352      0.578      11.0x     2.7x
loop_big         1.406     15.180      3.488      10.8x     2.5x
coreutils        0.058     13.362      0.836     230.4x    14.4x *
pipeline         0.244      0.223      0.120       0.9x     0.5x *
find             0.018      0.116      0.219       6.4x    12.2x *
startup         0.0106     0.0146     0.1089       1.4x    10.3x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', median of 5 samples, each the total of 100 consecutive launches / 100.

output agreement:
  loop        = Git Bash, = WSL
  arith       = Git Bash, = WSL
  func        = Git Bash, = WSL
  coreutils   = Git Bash, = WSL
  pipeline    = Git Bash, = WSL
  find        = Git Bash, = WSL
```

## 2026-10-18 11:49

```
date     : 2026-10-18 11:44:19
C#Bash   : /f/Koliada/Tools/bash/dist/Bash.exe   [dist (deployed)]
           C#Bash build 1.0.0+hg.7b2c529cd84f 324
Git Bash : F:/Tools/PortableGit/usr/bin/_bash.exe
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.40.1-microsoft-standard-WSL2
method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)
           rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = median of 5 samples, each total of 100 launches / 100

benchmark       C#Bash   Git Bash        WSL     vs Git   vs WSL
----------------------------------------------------------------------
loop             0.169      1.530      0.419       9.1x     2.5x
arith            0.245      2.111      0.626       8.6x     2.6x
func             0.213      2.345      0.583      11.0x     2.7x
loop_big         1.458     19.983      3.536      13.7x     2.4x
coreutils        0.058     14.618      0.890     252.0x    15.3x *
pipeline         0.260      0.263      0.125       1.0x     0.5x *
find             0.018      0.135      0.205       7.5x    11.4x *
startup         0.0092     0.0167     0.1097       1.8x    11.9x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', median of 5 samples, each the total of 100 consecutive launches / 100.

output agreement:
  loop        = Git Bash, = WSL
  arith       = Git Bash, = WSL
  func        = Git Bash, = WSL
  coreutils   = Git Bash, = WSL
  pipeline    = Git Bash, = WSL
  find        = Git Bash, = WSL
```

## 2026-10-18 11:55

```
date     : 2026-10-18 11:49:48
C#Bash   : F:/TEMP/claude/F--Koliada-Tools-bash/a6218fb2-86a7-48c3-bedd-2cb7a1a89778/scratchpad/rev320/Bash.exe   [--cs (NOT the deployed build)]
           C#Bash build 1.0.0+hg.8ae72c3b647d 320
Git Bash : F:/Tools/PortableGit/usr/bin/_bash.exe
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.40.1-microsoft-standard-WSL2
method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)
           rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = median of 5 samples, each total of 100 launches / 100

benchmark       C#Bash   Git Bash        WSL     vs Git   vs WSL
----------------------------------------------------------------------
loop             0.155      1.502      0.421       9.7x     2.7x
arith            0.241      2.073      0.623       8.6x     2.6x
func             0.212      2.303      0.579      10.9x     2.7x
loop_big         1.395     19.471      3.534      14.0x     2.5x
coreutils        0.056     13.808      0.821     246.6x    14.7x *
pipeline         0.245      0.223      0.127       0.9x     0.5x *
find             0.018      0.117      0.208       6.5x    11.6x *
startup         0.0098     0.0147     0.1077       1.5x    11.0x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', median of 5 samples, each the total of 100 consecutive launches / 100.

output agreement:
  loop        = Git Bash, = WSL
  arith       = Git Bash, = WSL
  func        = Git Bash, = WSL
  coreutils   = Git Bash, = WSL
  pipeline    = Git Bash, = WSL
  find        = Git Bash, = WSL
```

## 2026-10-18 12:00

```
date     : 2026-10-18 11:55:37
C#Bash   : /f/Koliada/Tools/bash/dist/Bash.exe   [dist (deployed)]
           C#Bash build 1.0.0+hg.7b2c529cd84f 324
Git Bash : F:/Tools/PortableGit/usr/bin/_bash.exe
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.40.1-microsoft-standard-WSL2
method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)
           rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = median of 5 samples, each total of 100 launches / 100

benchmark       C#Bash   Git Bash        WSL     vs Git   vs WSL
----------------------------------------------------------------------
loop             0.156      1.503      0.418       9.6x     2.7x
arith            0.239      2.082      0.635       8.7x     2.7x
func             0.209      2.296      0.582      11.0x     2.8x
loop_big         1.400     19.287      3.495      13.8x     2.5x
coreutils        0.056     13.594      0.834     242.7x    14.9x *
pipeline         0.238      0.225      0.109       0.9x     0.5x *
find             0.017      0.119      0.207       7.0x    12.2x *
startup         0.0085     0.0145     0.1058       1.7x    12.4x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', median of 5 samples, each the total of 100 consecutive launches / 100.

output agreement:
  loop        = Git Bash, = WSL
  arith       = Git Bash, = WSL
  func        = Git Bash, = WSL
  coreutils   = Git Bash, = WSL
  pipeline    = Git Bash, = WSL
  find        = Git Bash, = WSL
```

## 2026-10-18 17:25

```
date     : 2026-10-18 17:19:46
C#Bash   : /f/Koliada/Tools/bash/dist/Bash.exe   [dist (deployed)]
           C#Bash build 1.0.0+hg.7b2c529cd84f 324
Git Bash : F:/Tools/PortableGit/usr/bin/_bash.exe
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.40.1-microsoft-standard-WSL2
method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)
           rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = median of 5 samples, each total of 100 launches / 100

benchmark       C#Bash   Git Bash        WSL     vs Git   vs WSL
----------------------------------------------------------------------
loop             0.158      1.526      0.431       9.7x     2.7x
arith            0.241      2.093      0.636       8.7x     2.6x
func             0.208      2.345      0.592      11.3x     2.8x
loop_big         1.416     19.618      3.509      13.9x     2.5x
coreutils        0.057     14.252      0.849     250.0x    14.9x *
pipeline         0.245      0.262      0.120       1.1x     0.5x *
find             0.017      0.122      0.213       7.2x    12.5x *
startup         0.0089     0.0151     0.1146       1.7x    12.9x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', median of 5 samples, each the total of 100 consecutive launches / 100.

output agreement:
  loop        = Git Bash, = WSL
  arith       = Git Bash, = WSL
  func        = Git Bash, = WSL
  coreutils   = Git Bash, = WSL
  pipeline    = Git Bash, = WSL
  find        = Git Bash, = WSL
```

## 2026-10-18 17:30

```
date     : 2026-10-18 17:25:17
C#Bash   : /f/Koliada/Tools/bash/dist/Bash.exe   [dist (deployed)]
           C#Bash build 1.0.0+hg.7b2c529cd84f 324
Git Bash : F:/Tools/PortableGit/usr/bin/_bash.exe
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.40.1-microsoft-standard-WSL2
method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)
           rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = median of 5 samples, each total of 100 launches / 100

benchmark       C#Bash   Git Bash        WSL     vs Git   vs WSL
----------------------------------------------------------------------
loop             0.157      1.503      0.418       9.6x     2.7x
arith            0.235      2.025      0.599       8.6x     2.5x
func             0.205      2.282      0.574      11.1x     2.8x
loop_big         1.396     18.652      3.419      13.4x     2.4x
coreutils        0.055     13.664      0.811     248.4x    14.7x *
pipeline         0.243      0.231      0.116       1.0x     0.5x *
find             0.017      0.120      0.202       7.1x    11.9x *
startup         0.0089     0.0151     0.1113       1.7x    12.5x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', median of 5 samples, each the total of 100 consecutive launches / 100.

output agreement:
  loop        = Git Bash, = WSL
  arith       = Git Bash, = WSL
  func        = Git Bash, = WSL
  coreutils   = Git Bash, = WSL
  pipeline    = Git Bash, = WSL
  find        = Git Bash, = WSL
```

## 2026-10-18 17:36

```
date     : 2026-10-18 17:30:39
C#Bash   : /f/Koliada/Tools/bash/dist/Bash.exe   [dist (deployed)]
           C#Bash build 1.0.0+hg.7b2c529cd84f 324
Git Bash : F:/Tools/PortableGit/usr/bin/_bash.exe
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.40.1-microsoft-standard-WSL2
method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)
           rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = median of 5 samples, each total of 100 launches / 100

benchmark       C#Bash   Git Bash        WSL     vs Git   vs WSL
----------------------------------------------------------------------
loop             0.156      1.489      0.417       9.5x     2.7x
arith            0.236      2.051      0.613       8.7x     2.6x
func             0.206      2.304      0.569      11.2x     2.8x
loop_big         1.389     18.946      3.404      13.6x     2.5x
coreutils        0.057     14.342      0.858     251.6x    15.1x *
pipeline         0.247      0.282      0.130       1.1x     0.5x *
find             0.017      0.117      0.209       6.9x    12.3x *
startup         0.0091     0.0150     0.1164       1.6x    12.8x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', median of 5 samples, each the total of 100 consecutive launches / 100.

output agreement:
  loop        = Git Bash, = WSL
  arith       = Git Bash, = WSL
  func        = Git Bash, = WSL
  coreutils   = Git Bash, = WSL
  pipeline    = Git Bash, = WSL
  find        = Git Bash, = WSL
```

## 2026-10-18 17:42

```
date     : 2026-10-18 17:37:03
C#Bash   : /f/Koliada/Tools/bash/dist/Bash.exe   [dist (deployed)]
           C#Bash build 1.0.0+hg.7b2c529cd84f 324
Git Bash : F:/Tools/PortableGit/usr/bin/_bash.exe
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.40.1-microsoft-standard-WSL2
method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)
           rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = median of 5 samples, each total of 100 launches / 100

benchmark       C#Bash   Git Bash        WSL     vs Git   vs WSL
----------------------------------------------------------------------
loop             0.157      1.501      0.418       9.6x     2.7x
arith            0.238      2.064      0.626       8.7x     2.6x
func             0.204      2.289      0.574      11.2x     2.8x
loop_big         1.393     19.313      3.421      13.9x     2.5x
coreutils        0.062     14.114      0.891     227.6x    14.4x *
pipeline         0.252      0.257      0.121       1.0x     0.5x *
find             0.017      0.130      0.204       7.6x    12.0x *
startup         0.0089     0.0151     0.1116       1.7x    12.5x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', median of 5 samples, each the total of 100 consecutive launches / 100.

output agreement:
  loop        = Git Bash, = WSL
  arith       = Git Bash, = WSL
  func        = Git Bash, = WSL
  coreutils   = Git Bash, = WSL
  pipeline    = Git Bash, = WSL
  find        = Git Bash, = WSL
```

## 2026-10-18 18:26

```
date     : 2026-10-18 18:21:23
C#Bash   : /f/Koliada/Tools/bash/dist/Bash.exe   [dist (deployed)]
           C#Bash build 1.0.0+hg.7b2c529cd84f 324
Git Bash : F:/Tools/PortableGit/usr/bin/_bash.exe
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.40.1-microsoft-standard-WSL2
method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)
           rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = median of 5 samples, each total of 100 launches / 100
           no LANG or LC_* passed to any shell (Git Bash as Claude Code runs it: C locale)

benchmark       C#Bash   Git Bash        WSL     vs Git   vs WSL
----------------------------------------------------------------------
loop             0.157      1.512      0.431       9.6x     2.7x
arith            0.240      2.088      0.638       8.7x     2.7x
func             0.209      2.325      0.581      11.1x     2.8x
loop_big         1.420     15.036      3.397      10.6x     2.4x
coreutils        0.056     13.814      0.851     246.7x    15.2x *
pipeline         0.243      0.230      0.121       0.9x     0.5x *
find             0.017      0.123      0.222       7.2x    13.1x *
startup         0.0088     0.0150     0.1093       1.7x    12.4x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', median of 5 samples, each the total of 100 consecutive launches / 100.

output agreement:
  loop        = Git Bash, = WSL
  arith       = Git Bash, = WSL
  func        = Git Bash, = WSL
  coreutils   = Git Bash, = WSL
  pipeline    = Git Bash, = WSL
  find        = Git Bash, = WSL
```

## 2026-10-19 04:20

```
date     : 2026-10-19 04:15:24
C#Bash   : /f/Koliada/Tools/bash/dist/Bash.exe   [dist (deployed)]
           C#Bash build 1.0.0+hg.7b2c529cd84f 324
Git Bash : F:/Tools/PortableGit/bin/bash.exe
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.40.1-microsoft-standard-WSL2
method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)
           rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = median of 5 samples, each total of 100 launches / 100
           no LANG or LC_* passed to any shell (Git Bash as Claude Code runs it: C locale)

benchmark       C#Bash   Git Bash        WSL     vs Git   vs WSL
----------------------------------------------------------------------
loop             0.160      1.506      0.425       9.4x     2.7x
arith            0.239      2.067      0.613       8.6x     2.6x
func             0.207      2.302      0.577      11.1x     2.8x
loop_big         1.393     14.958      3.509      10.7x     2.5x
coreutils        0.056     14.445      0.813     257.9x    14.5x *
pipeline         0.240      0.253      0.115       1.1x     0.5x *
find             0.017      0.129      0.203       7.6x    11.9x *
startup         0.0087     0.0233     0.1105       2.7x    12.7x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', median of 5 samples, each the total of 100 consecutive launches / 100.

output agreement:
  loop        = Git Bash, = WSL
  arith       = Git Bash, = WSL
  func        = Git Bash, = WSL
  coreutils   = Git Bash, = WSL
  pipeline    = Git Bash, = WSL
  find        = Git Bash, = WSL
```

## 2026-10-19 18:50

```
date     : 2026-10-19 18:45:04
C#Bash   : /f/Koliada/Tools/bash/dist/Bash.exe   [dist (deployed)]
           C#Bash build 1.0.0+hg.7b2c529cd84f 324
Git Bash : F:/Tools/PortableGit/bin/bash.exe
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.40.1-microsoft-standard-WSL2
method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)
           rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = median of 5 samples, each total of 100 launches / 100
           no LANG or LC_* passed to any shell (Git Bash as Claude Code runs it: C locale)

benchmark       C#Bash   Git Bash        WSL     vs Git   vs WSL
----------------------------------------------------------------------
loop             0.162      1.562      0.435       9.6x     2.7x
arith            0.249      2.114      0.637       8.5x     2.6x
func             0.213      2.386      0.582      11.2x     2.7x
loop_big         1.445     15.543      3.488      10.8x     2.4x
coreutils        0.060     15.561      0.856     259.4x    14.3x *
pipeline         0.243      0.294      0.134       1.2x     0.6x *
find             0.017      0.134      0.221       7.9x    13.0x *
startup         0.0089     0.0236     0.1161       2.7x    13.0x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', median of 5 samples, each the total of 100 consecutive launches / 100.

output agreement:
  loop        = Git Bash, = WSL
  arith       = Git Bash, = WSL
  func        = Git Bash, = WSL
  coreutils   = Git Bash, = WSL
  pipeline    = Git Bash, = WSL
  find        = Git Bash, = WSL
```

## 2026-10-28 03:14

```
date     : 2026-10-28 03:09:13
C#Bash   : /f/Koliada/Tools/bash/dist/Bash.exe   [dist (deployed)]
           C#Bash build 1.0.0+hg.e521ecbee024 424
Git Bash : F:/Tools/PortableGit/bin/bash.exe
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.54.1-microsoft-standard-WSL2
method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)
           rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = median of 5 samples, each total of 100 launches / 100
           no LANG or LC_* passed to any shell (Git Bash as Claude Code runs it: C locale)

benchmark       C#Bash   Git Bash        WSL     vs Git   vs WSL
----------------------------------------------------------------------
loop             0.157      1.557      0.412       9.9x     2.6x
arith            0.246      2.064      0.601       8.4x     2.4x
func             0.207      2.305      0.571      11.1x     2.8x
loop_big         1.406     14.927      3.462      10.6x     2.5x
coreutils        0.052     13.309      0.822     255.9x    15.8x *
pipeline         0.156      0.322      0.119       2.1x     0.8x *
find             0.016      0.131      0.221       8.2x    13.8x *
startup         0.0089     0.0216     0.0926       2.4x    10.4x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', median of 5 samples, each the total of 100 consecutive launches / 100.

output agreement:
  loop        = Git Bash, = WSL
  arith       = Git Bash, = WSL
  func        = Git Bash, = WSL
  coreutils   = Git Bash, = WSL
  pipeline    = Git Bash, = WSL
  find        = Git Bash, = WSL
```

## 2026-10-28 10:39

```
date     : 2026-10-28 10:34:23
C#Bash   : /f/Koliada/Tools/bash/dist/Bash.exe   [dist (deployed)]
           C#Bash build 1.0.0+hg.95c54cea077f 445
Git Bash : F:/Tools/PortableGit/bin/bash.exe
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.54.1-microsoft-standard-WSL2
method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)
           rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = median of 5 samples, each total of 100 launches / 100
           no LANG or LC_* passed to any shell (Git Bash as Claude Code runs it: C locale)

benchmark       C#Bash   Git Bash        WSL     vs Git   vs WSL
----------------------------------------------------------------------
loop             0.162      1.503      0.418       9.3x     2.6x
arith            0.253      2.084      0.599       8.2x     2.4x
func             0.228      2.305      0.562      10.1x     2.5x
loop_big         1.534     20.058      3.452      13.1x     2.3x
coreutils        0.052     14.225      0.775     273.6x    14.9x *
pipeline         0.080      0.236      0.110       2.9x     1.4x *
find             0.014      0.132      0.197       9.4x    14.1x *
startup         0.0084     0.0271     0.1021       3.2x    12.2x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', median of 5 samples, each the total of 100 consecutive launches / 100.

output agreement:
  loop        = Git Bash, = WSL
  arith       = Git Bash, = WSL
  func        = Git Bash, = WSL
  coreutils   = Git Bash, = WSL
  pipeline    = Git Bash, = WSL
  find        = Git Bash, = WSL
```

## 2026-10-28 11:03

```
date     : 2026-10-28 10:57:55
C#Bash   : /f/Koliada/Tools/bash/dist/Bash.exe   [dist (deployed)]
           C#Bash build 1.0.0+hg.a65944c9ec7c 448
Git Bash : F:/Tools/PortableGit/bin/bash.exe
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.54.1-microsoft-standard-WSL2
method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)
           rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = median of 5 samples, each total of 100 launches / 100
           no LANG or LC_* passed to any shell (Git Bash as Claude Code runs it: C locale)

benchmark       C#Bash   Git Bash        WSL     vs Git   vs WSL
----------------------------------------------------------------------
loop             0.154      1.499      0.406       9.7x     2.6x
arith            0.244      2.212      0.629       9.1x     2.6x
func             0.216      2.353      0.586      10.9x     2.7x
loop_big         1.435     19.984      3.401      13.9x     2.4x
coreutils        0.055     15.252      0.821     277.3x    14.9x *
pipeline         0.080      0.243      0.105       3.0x     1.3x *
find             0.015      0.131      0.206       8.7x    13.7x *
startup         0.0086     0.0236     0.1035       2.7x    12.0x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', median of 5 samples, each the total of 100 consecutive launches / 100.

output agreement:
  loop        = Git Bash, = WSL
  arith       = Git Bash, = WSL
  func        = Git Bash, = WSL
  coreutils   = Git Bash, = WSL
  pipeline    = Git Bash, = WSL
  find        = Git Bash, = WSL
```

## 2026-10-29 07:15

```
date     : 2026-10-29 07:10:48
C#Bash   : /f/Koliada/Tools/bash/dist/Bash.exe   [dist (deployed)]
           C#Bash build 1.0.0+hg.90217e15c14f 472
Git Bash : F:/Tools/PortableGit/bin/bash.exe
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.54.1-microsoft-standard-WSL2
method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)
           rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = median of 5 samples, each total of 100 launches / 100
           no LANG or LC_* passed to any shell (Git Bash as Claude Code runs it: C locale)

benchmark       C#Bash   Git Bash        WSL     vs Git   vs WSL
----------------------------------------------------------------------
loop             0.153      1.490      0.400       9.7x     2.6x
arith            0.242      2.064      0.615       8.5x     2.5x
func             0.211      2.301      0.573      10.9x     2.7x
loop_big         1.418     15.673      3.440      11.1x     2.4x
coreutils        0.053     14.566      0.802     274.8x    15.1x *
pipeline         0.081      0.248      0.116       3.1x     1.4x *
find             0.015      0.132      0.209       8.8x    13.9x *
startup         0.0086     0.0275     0.1087       3.2x    12.6x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', median of 5 samples, each the total of 100 consecutive launches / 100.

output agreement:
  loop        = Git Bash, = WSL
  arith       = Git Bash, = WSL
  func        = Git Bash, = WSL
  coreutils   = Git Bash, = WSL
  pipeline    = Git Bash, = WSL
  find        = Git Bash, = WSL
```

## 2026-10-30 11:20

```
date     : 2026-10-30 11:15:08
C#Bash   : /f/Koliada/Tools/bash/dist/Bash.exe   [dist (deployed)]
           C#Bash build 1.0.0+hg.0e51bfc3ec9c 511
Git Bash : F:/Tools/PortableGit/bin/bash.exe
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.54.1-microsoft-standard-WSL2
method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)
           rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = median of 5 samples, each total of 100 launches / 100
           no LANG or LC_* passed to any shell (Git Bash as Claude Code runs it: C locale)

benchmark       C#Bash   Git Bash        WSL     vs Git   vs WSL
----------------------------------------------------------------------
loop             0.152      1.488      0.404       9.8x     2.7x
arith            0.235      2.063      0.618       8.8x     2.6x
func             0.210      2.291      0.567      10.9x     2.7x
loop_big         1.403     19.202      3.413      13.7x     2.4x
coreutils        0.053     14.481      0.816     273.2x    15.4x *
pipeline         0.081      0.244      0.122       3.0x     1.5x *
find             0.014      0.129      0.208       9.2x    14.9x *
startup         0.0086     0.0236     0.1018       2.7x    11.8x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', median of 5 samples, each the total of 100 consecutive launches / 100.

output agreement:
  loop        = Git Bash, = WSL
  arith       = Git Bash, = WSL
  func        = Git Bash, = WSL
  coreutils   = Git Bash, = WSL
  pipeline    = Git Bash, = WSL
  find        = Git Bash, = WSL
```

## 2026-10-30 12:10

```
date     : 2026-10-30 12:05:08
C#Bash   : /f/Koliada/Tools/bash/dist/Bash.exe   [dist (deployed)]
           C#Bash build 1.0.0+hg.0aba68e3e960 520
Git Bash : F:/Tools/PortableGit/bin/bash.exe
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.54.1-microsoft-standard-WSL2
method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)
           rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = median of 5 samples, each total of 100 launches / 100
           no LANG or LC_* passed to any shell (Git Bash as Claude Code runs it: C locale)

benchmark       C#Bash   Git Bash        WSL     vs Git   vs WSL
----------------------------------------------------------------------
loop             0.154      1.489      0.404       9.7x     2.6x
arith            0.246      2.065      0.610       8.4x     2.5x
func             0.210      2.306      0.567      11.0x     2.7x
loop_big         1.437     19.244      3.430      13.4x     2.4x
coreutils        0.054     14.496      0.820     268.4x    15.2x *
pipeline         0.081      0.244      0.122       3.0x     1.5x *
find             0.015      0.129      0.201       8.6x    13.4x *
startup         0.0084     0.0228     0.1016       2.7x    12.1x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', median of 5 samples, each the total of 100 consecutive launches / 100.

output agreement:
  loop        = Git Bash, = WSL
  arith       = Git Bash, = WSL
  func        = Git Bash, = WSL
  coreutils   = Git Bash, = WSL
  pipeline    = Git Bash, = WSL
  find        = Git Bash, = WSL
```

## 2026-10-30 16:34

```
date     : 2026-10-30 16:29:16
C#Bash   : /f/Koliada/Tools/bash/dist/Bash.exe   [dist (deployed)]
           C#Bash build 1.0.0+hg.2bb8c1a933b2 532
Git Bash : F:/Tools/PortableGit/bin/bash.exe
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.54.1-microsoft-standard-WSL2
method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)
           rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = median of 5 samples, each total of 100 launches / 100
           no LANG or LC_* passed to any shell (Git Bash as Claude Code runs it: C locale)

benchmark       C#Bash   Git Bash        WSL     vs Git   vs WSL
----------------------------------------------------------------------
loop             0.156      1.609      0.443      10.3x     2.8x
arith            0.250      2.103      0.622       8.4x     2.5x
func             0.217      2.347      0.574      10.8x     2.6x
loop_big         1.468     19.384      3.492      13.2x     2.4x
coreutils        0.054     14.296      0.795     264.7x    14.7x *
pipeline         0.081      0.243      0.114       3.0x     1.4x *
find             0.015      0.129      0.198       8.6x    13.2x *
startup         0.0088     0.0232     0.1013       2.6x    11.5x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', median of 5 samples, each the total of 100 consecutive launches / 100.

output agreement:
  loop        = Git Bash, = WSL
  arith       = Git Bash, = WSL
  func        = Git Bash, = WSL
  coreutils   = Git Bash, = WSL
  pipeline    = Git Bash, = WSL
  find        = Git Bash, = WSL
```

## 2026-10-31 07:47

```
date     : 2026-10-31 07:42:02
C#Bash   : /f/Koliada/Tools/bash/dist/Bash.exe   [dist (deployed)]
           C#Bash build 1.0.0+hg.fef4ff758d6c 536
Git Bash : F:/Tools/PortableGit/bin/bash.exe
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.54.1-microsoft-standard-WSL2
method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)
           rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = median of 5 samples, each total of 100 launches / 100
           no LANG or LC_* passed to any shell (Git Bash as Claude Code runs it: C locale)

benchmark       C#Bash   Git Bash        WSL     vs Git   vs WSL
----------------------------------------------------------------------
loop             0.159      1.514      0.416       9.5x     2.6x
arith            0.252      2.100      0.634       8.3x     2.5x
func             0.217      2.345      0.582      10.8x     2.7x
loop_big         1.475     19.654      3.475      13.3x     2.4x
coreutils        0.055     14.512      0.786     263.9x    14.3x *
pipeline         0.082      0.249      0.132       3.0x     1.6x *
find             0.015      0.134      0.213       8.9x    14.2x *
startup         0.0087     0.0230     0.1066       2.6x    12.3x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', median of 5 samples, each the total of 100 consecutive launches / 100.

output agreement:
  loop        = Git Bash, = WSL
  arith       = Git Bash, = WSL
  func        = Git Bash, = WSL
  coreutils   = Git Bash, = WSL
  pipeline    = Git Bash, = WSL
  find        = Git Bash, = WSL
```

## 2026-10-31 12:01

```
date     : 2026-10-31 11:56:31
C#Bash   : /f/Koliada/Tools/bash/dist/Bash.exe   [dist (deployed)]
           C#Bash build 1.0.0+hg.d033c294eedb 553
Git Bash : F:/Tools/PortableGit/bin/bash.exe
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.54.1-microsoft-standard-WSL2
method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)
           rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = median of 5 samples, each total of 100 launches / 100
           no LANG or LC_* passed to any shell (Git Bash as Claude Code runs it: C locale)

benchmark       C#Bash   Git Bash        WSL     vs Git   vs WSL
----------------------------------------------------------------------
loop             0.161      1.541      0.435       9.6x     2.7x
arith            0.251      2.127      0.636       8.5x     2.5x
func             0.222      2.381      0.582      10.7x     2.6x
loop_big         1.499     19.791      3.532      13.2x     2.4x
coreutils        0.057     14.425      0.845     253.1x    14.8x *
pipeline         0.085      0.265      0.121       3.1x     1.4x *
find             0.015      0.133      0.226       8.9x    15.1x *
startup         0.0087     0.0230     0.1023       2.6x    11.8x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', median of 5 samples, each the total of 100 consecutive launches / 100.

output agreement:
  loop        = Git Bash, = WSL
  arith       = Git Bash, = WSL
  func        = Git Bash, = WSL
  coreutils   = Git Bash, = WSL
  pipeline    = Git Bash, = WSL
  find        = Git Bash, = WSL
```

## 2026-11-01 09:36

```
date     : 2026-11-01 09:31:44
C#Bash   : /f/Koliada/Tools/bash/dist/Bash.exe   [dist (deployed)]
           C#Bash build 1.0.0+hg.fae0fce5898a 583
Git Bash : F:/Tools/PortableGit/bin/bash.exe
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.54.1-microsoft-standard-WSL2
method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)
           rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = median of 5 samples, each total of 100 launches / 100
           no LANG or LC_* passed to any shell (Git Bash as Claude Code runs it: C locale)

benchmark       C#Bash   Git Bash        WSL     vs Git   vs WSL
----------------------------------------------------------------------
loop             0.158      1.515      0.478       9.6x     3.0x
arith            0.260      2.090      0.639       8.0x     2.5x
func             0.213      2.315      0.594      10.9x     2.8x
loop_big         1.430     15.148      3.478      10.6x     2.4x
coreutils        0.053     14.277      0.831     269.4x    15.7x *
pipeline         0.085      0.250      0.125       2.9x     1.5x *
find             0.015      0.132      0.221       8.8x    14.7x *
startup         0.0088     0.0236     0.1100       2.7x    12.5x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', median of 5 samples, each the total of 100 consecutive launches / 100.

output agreement:
  loop        = Git Bash, = WSL
  arith       = Git Bash, = WSL
  func        = Git Bash, = WSL
  coreutils   = Git Bash, = WSL
  pipeline    = Git Bash, = WSL
  find        = Git Bash, = WSL
```

## 2026-11-02 06:14

```
date     : 2026-11-02 06:09:27
C#Bash   : /f/Koliada/Tools/bash/dist/Bash.exe   [dist (deployed)]
           C#Bash build 1.0.0+hg.bb16599152be 612
Git Bash : F:/Tools/PortableGit/bin/bash.exe
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.54.1-microsoft-standard-WSL2
method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)
           rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = median of 5 samples, each total of 100 launches / 100
           no LANG or LC_* passed to any shell (Git Bash as Claude Code runs it: C locale)

benchmark       C#Bash   Git Bash        WSL     vs Git   vs WSL
----------------------------------------------------------------------
loop             0.164      1.512      0.458       9.2x     2.8x
arith            0.247      2.098      0.648       8.5x     2.6x
func             0.220      2.307      0.585      10.5x     2.7x
loop_big         1.440     19.674      3.503      13.7x     2.4x
coreutils        0.055     14.496      0.895     263.6x    16.3x *
pipeline         0.090      0.280      0.128       3.1x     1.4x *
find             0.015      0.135      0.236       9.0x    15.7x *
startup         0.0092     0.0242     0.1138       2.6x    12.4x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', median of 5 samples, each the total of 100 consecutive launches / 100.

output agreement:
  loop        = Git Bash, = WSL
  arith       = Git Bash, = WSL
  func        = Git Bash, = WSL
  coreutils   = Git Bash, = WSL
  pipeline    = Git Bash, = WSL
  find        = Git Bash, = WSL
```

## 2026-11-03 12:18

```
date     : 2026-11-03 12:13:20
C#Bash   : /f/Koliada/Tools/bash/dist/Bash.exe   [dist (deployed)]
           C#Bash build 1.0.0+hg.ab4523413417 635
Git Bash : F:/Tools/PortableGit/bin/bash.exe
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.54.1-microsoft-standard-WSL2
method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)
           rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = median of 5 samples, each total of 100 launches / 100
           no LANG or LC_* passed to any shell (Git Bash as Claude Code runs it: C locale)

benchmark       C#Bash   Git Bash        WSL     vs Git   vs WSL
----------------------------------------------------------------------
loop             0.153      1.491      0.421       9.7x     2.8x
arith            0.244      2.075      0.626       8.5x     2.6x
func             0.212      2.308      0.585      10.9x     2.8x
loop_big         1.430     15.061      3.467      10.5x     2.4x
coreutils        0.053     13.889      0.825     262.1x    15.6x *
pipeline         0.086      0.243      0.131       2.8x     1.5x *
find             0.015      0.129      0.214       8.6x    14.3x *
startup         0.0089     0.0231     0.1131       2.6x    12.7x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', median of 5 samples, each the total of 100 consecutive launches / 100.

output agreement:
  loop        = Git Bash, = WSL
  arith       = Git Bash, = WSL
  func        = Git Bash, = WSL
  coreutils   = Git Bash, = WSL
  pipeline    = Git Bash, = WSL
  find        = Git Bash, = WSL
```

## 2026-11-05 16:42

```
date     : 2026-11-05 16:37:46
C#Bash   : /f/Koliada/Tools/bash/dist/Bash.exe   [dist (deployed)]
           C#Bash build 1.0.0+hg.ca2e508ee62a 651
Git Bash : F:/Tools/PortableGit/bin/bash.exe
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.54.1-microsoft-standard-WSL2
method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)
           rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = median of 5 samples, each total of 100 launches / 100
           no LANG or LC_* passed to any shell (Git Bash as Claude Code runs it: C locale)

benchmark       C#Bash   Git Bash        WSL     vs Git   vs WSL
----------------------------------------------------------------------
loop             0.155      1.525      0.437       9.8x     2.8x
arith            0.250      2.081      0.643       8.3x     2.6x
func             0.222      2.341      0.601      10.5x     2.7x
loop_big         1.500     15.600      3.654      10.4x     2.4x
coreutils        0.055     15.246      0.850     277.2x    15.5x *
pipeline         0.087      0.262      0.137       3.0x     1.6x *
find             0.015      0.129      0.231       8.6x    15.4x *
startup         0.0095     0.0245     0.1210       2.6x    12.7x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', median of 5 samples, each the total of 100 consecutive launches / 100.

output agreement:
  loop        = Git Bash, = WSL
  arith       = Git Bash, = WSL
  func        = Git Bash, = WSL
  coreutils   = Git Bash, = WSL
  pipeline    = Git Bash, = WSL
  find        = Git Bash, = WSL
```

## 2026-11-05 17:29

```
date     : 2026-11-05 17:24:13
C#Bash   : /f/Koliada/Tools/bash/dist/Bash.exe   [dist (deployed)]
           C#Bash build 1.0.0+hg.1b49b65f649f 655
Git Bash : F:/Tools/PortableGit/bin/bash.exe
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.54.1-microsoft-standard-WSL2
method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)
           rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = median of 5 samples, each total of 100 launches / 100
           no LANG or LC_* passed to any shell (Git Bash as Claude Code runs it: C locale)

benchmark       C#Bash   Git Bash        WSL     vs Git   vs WSL
----------------------------------------------------------------------
loop             0.158      1.490      0.453       9.4x     2.9x
arith            0.251      2.088      0.639       8.3x     2.5x
func             0.211      2.309      0.598      10.9x     2.8x
loop_big         1.452     15.240      3.552      10.5x     2.4x
coreutils        0.058     14.335      0.816     247.2x    14.1x *
pipeline         0.090      0.263      0.134       2.9x     1.5x *
find             0.016      0.133      0.243       8.3x    15.2x *
startup         0.0091     0.0235     0.1456       2.6x    16.0x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', median of 5 samples, each the total of 100 consecutive launches / 100.

output agreement:
  loop        = Git Bash, = WSL
  arith       = Git Bash, = WSL
  func        = Git Bash, = WSL
  coreutils   = Git Bash, = WSL
  pipeline    = Git Bash, = WSL
  find        = Git Bash, = WSL
```

## 2026-11-07 08:31

```
date     : 2026-11-07 08:25:22
C#Bash   : /f/Koliada/Tools/bash/dist/Bash.exe   [dist (deployed)]
           C#Bash build 1.0.0+hg.1d3f4ab0198e 681
Git Bash : F:/Tools/PortableGit/bin/bash.exe
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.54.1-microsoft-standard-WSL2
method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)
           rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = median of 5 samples, each total of 100 launches / 100
           no LANG or LC_* passed to any shell (Git Bash as Claude Code runs it: C locale)

benchmark       C#Bash   Git Bash        WSL     vs Git   vs WSL
----------------------------------------------------------------------
loop             0.165      1.544      0.462       9.4x     2.8x
arith            0.252      2.141      0.649       8.5x     2.6x
func             0.214      2.379      0.609      11.1x     2.8x
loop_big         1.514     19.878      3.567      13.1x     2.4x
coreutils        0.060     16.573      0.883     276.2x    14.7x *
pipeline         0.094      0.330      0.157       3.5x     1.7x *
find             0.015      0.134      0.243       8.9x    16.2x *
startup         0.0102     0.0263     0.1369       2.6x    13.4x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', median of 5 samples, each the total of 100 consecutive launches / 100.

output agreement:
  loop        = Git Bash, = WSL
  arith       = Git Bash, = WSL
  func        = Git Bash, = WSL
  coreutils   = Git Bash, = WSL
  pipeline    = Git Bash, = WSL
  find        = Git Bash, = WSL
```

## 2026-11-08 07:39

```
date     : 2026-11-08 07:33:34
host     : bash 4.4.23(1)-release   (the shell running this script)
C#Bash   : /f/Koliada/Tools/bash/dist/Bash.exe   [dist (deployed)]
           C#Bash build 1.0.0+hg.63492c1217e6 704
Git Bash : F:/Tools/PortableGit-2.28.0/bin/bash.exe
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.54.1-microsoft-standard-WSL2
method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)
           rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = median of 5 samples, each total of 100 launches / 100
           no LANG or LC_* passed to any shell (Git Bash as Claude Code runs it: C locale)
           baseline = benchtimer --sieve (primes below 10,000,000, one thread), best of 9 (mean too);
           launch = C:/Windows/System32/HOSTNAME.EXE (14848 bytes) timed as startup is
baseline : before sieve 0.0358 s (mean 0.0390) +15.5% vs quiet 0.0310   launch 0.0079 s +3.9% vs quiet 0.0076

benchmark       C#Bash   Git Bash        WSL     vs Git   vs WSL
----------------------------------------------------------------------
loop             0.164      1.580      0.477       9.6x     2.9x
arith            0.251      2.110      0.661       8.4x     2.6x
func             0.233      2.377      0.613      10.2x     2.6x
loop_big         1.519     15.660      3.631      10.3x     2.4x
coreutils        0.066     16.318      0.910     247.2x    13.8x *
pipeline         0.095      0.282      0.137       3.0x     1.4x *
find             0.015      0.155      0.264      10.3x    17.6x *
startup         0.0109     0.0262     0.1369       2.4x    12.6x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', median of 5 samples, each the total of 100 consecutive launches / 100.
baseline : after  sieve 0.0304 s (mean 0.0314) -1.9% vs quiet 0.0310   launch 0.0074 s -2.6% vs quiet 0.0076

output agreement:
  loop        = Git Bash, = WSL
  arith       = Git Bash, = WSL
  func        = Git Bash, = WSL
  coreutils   = Git Bash, = WSL
  pipeline    = Git Bash, = WSL
  find        = Git Bash, = WSL
```

## 2026-11-08 07:44

```
date     : 2026-11-08 07:39:12
host     : bash 5.1.0-koliada   (the shell running this script)
C#Bash   : F:/Koliada/Tools/bash/dist/Bash.exe   [dist (deployed)]
           C#Bash build 1.0.0+hg.63492c1217e6 704
Git Bash : F:/Tools/PortableGit-2.28.0/bin/bash.exe
           bash 4.4.23(1)-release
WSL bash : /c/WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.54.1-microsoft-standard-WSL2
method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)
           rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = median of 5 samples, each total of 100 launches / 100
           no LANG or LC_* passed to any shell (Git Bash as Claude Code runs it: C locale)
           baseline = benchtimer --sieve (primes below 10,000,000, one thread), best of 9 (mean too);
           launch = C:/Windows/System32/HOSTNAME.EXE (14848 bytes) timed as startup is
baseline : before sieve 0.0303 s (mean 0.0315) -2.3% vs quiet 0.0310   launch 0.0077 s +1.3% vs quiet 0.0076

benchmark       C#Bash   Git Bash        WSL     vs Git   vs WSL
----------------------------------------------------------------------
loop             0.165      1.533       FAIL       9.3x        -
arith            0.255      2.097       FAIL       8.2x        -
func             0.230      2.369       FAIL      10.3x        -
loop_big         1.521     15.431       FAIL      10.1x        -
coreutils        0.065     16.205       FAIL     249.3x        - *
pipeline         0.098      0.332       FAIL       3.4x        - *
find             0.018      0.140       FAIL       7.8x        - *
startup         0.0125     0.0268     0.1359       2.1x    10.9x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', median of 5 samples, each the total of 100 consecutive launches / 100.
baseline : after  sieve 0.0299 s (mean 0.0305) -3.5% vs quiet 0.0310   launch 0.0073 s -3.9% vs quiet 0.0076

output agreement:
  loop        = Git Bash, = WSL
  arith       = Git Bash, = WSL
  func        = Git Bash, = WSL
  coreutils   = Git Bash, = WSL
  pipeline    = Git Bash, = WSL
  find        = Git Bash, = WSL
```

## 2026-11-08 07:49

```
date     : 2026-11-08 07:44:17
host     : bash 4.4.23(1)-release   (the shell running this script)
C#Bash   : /f/Koliada/Tools/bash/dist/Bash.exe   [dist (deployed)]
           C#Bash build 1.0.0+hg.63492c1217e6 704
Git Bash : F:/Tools/PortableGit-2.28.0/bin/bash.exe
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.54.1-microsoft-standard-WSL2
method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)
           rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = median of 5 samples, each total of 100 launches / 100
           no LANG or LC_* passed to any shell (Git Bash as Claude Code runs it: C locale)
           baseline = benchtimer --sieve (primes below 10,000,000, one thread), best of 9 (mean too);
           launch = C:/Windows/System32/HOSTNAME.EXE (14848 bytes) timed as startup is
baseline : before sieve 0.0307 s (mean 0.0318) -1.0% vs quiet 0.0310   launch 0.0076 s +0.0% vs quiet 0.0076

benchmark       C#Bash   Git Bash        WSL     vs Git   vs WSL
----------------------------------------------------------------------
loop             0.168      1.535      0.444       9.1x     2.6x
arith            0.254      2.088      0.653       8.2x     2.6x
func             0.216      2.359      0.609      10.9x     2.8x
loop_big         1.498     15.428      3.565      10.3x     2.4x
coreutils        0.060     16.193      0.898     269.9x    15.0x *
pipeline         0.093      0.329      0.160       3.5x     1.7x *
find             0.016      0.127      0.233       7.9x    14.6x *
startup         0.0111     0.0257     0.1361       2.3x    12.3x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', median of 5 samples, each the total of 100 consecutive launches / 100.
baseline : after  sieve 0.0295 s (mean 0.0302) -4.8% vs quiet 0.0310   launch 0.0077 s +1.3% vs quiet 0.0076

output agreement:
  loop        = Git Bash, = WSL
  arith       = Git Bash, = WSL
  func        = Git Bash, = WSL
  coreutils   = Git Bash, = WSL
  pipeline    = Git Bash, = WSL
  find        = Git Bash, = WSL
```

## 2026-11-09 05:34

```
date     : 2026-11-09 05:28:51
host     : bash 4.4.23(1)-release   (the shell running this script)
C#Bash   : /f/Koliada/Tools/bash/dist/Bash.exe   [dist (deployed)]
           C#Bash build 1.0.0+hg.c03e8d7a95c5 726
Git Bash : F:/Tools/PortableGit-2.28.0/bin/bash.exe
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.54.1-microsoft-standard-WSL2
method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)
           rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = median of 5 samples, each total of 100 launches / 100
           no LANG or LC_* passed to any shell (Git Bash as Claude Code runs it: C locale)
           baseline = benchtimer --sieve (primes below 10,000,000, one thread), best of 9 (mean too);
           launch = C:/Windows/System32/HOSTNAME.EXE (14848 bytes) timed as startup is
baseline : before sieve 0.0307 s (mean 0.0317) -1.0% vs quiet 0.0310   launch 0.0077 s +1.3% vs quiet 0.0076

benchmark       C#Bash   Git Bash        WSL     vs Git   vs WSL
                        4.4.23(1)
----------------------------------------------------------------------
loop             0.163      1.550      0.432       9.5x     2.7x
arith            0.254      2.115      0.679       8.3x     2.7x
func             0.222      2.371      0.613      10.7x     2.8x
loop_big         1.508     19.738      3.595      13.1x     2.4x
coreutils        0.060     16.842      0.909     280.7x    15.2x *
pipeline         0.093      0.307      0.176       3.3x     1.9x *
find             0.016      0.143      0.272       8.9x    17.0x *
startup         0.0107     0.0265     0.1388       2.5x    13.0x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', median of 5 samples, each the total of 100 consecutive launches / 100.
baseline : after  sieve 0.0307 s (mean 0.0318) -1.0% vs quiet 0.0310   launch 0.0074 s -2.6% vs quiet 0.0076

output agreement:
  loop        = Git Bash, = WSL
  arith       = Git Bash, = WSL
  func        = Git Bash, = WSL
  coreutils   = Git Bash, = WSL
  pipeline    = Git Bash, = WSL
  find        = Git Bash, = WSL
```

## 2026-11-11 11:01

```
date     : 2026-11-11 10:55:37
host     : bash 4.4.23(1)-release   (the shell running this script)
C#Bash   : /f/Koliada/Tools/bash/dist/Bash.exe   [dist (deployed)]
           C#Bash build 1.0.0+hg.477562b19803 754
Git Bash : F:/Tools/PortableGit-2.28.0/bin/bash.exe
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.54.1-microsoft-standard-WSL2
method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)
           rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = median of 5 samples, each total of 100 launches / 100
           no LANG or LC_* passed to any shell (Git Bash as Claude Code runs it: C locale)
           baseline = benchtimer --sieve (primes below 10,000,000, one thread), best of 9 (mean too);
           launch = C:/Windows/System32/HOSTNAME.EXE (14848 bytes) timed as startup is
baseline : before sieve 0.0313 s (mean 0.0329) +1.0% vs quiet 0.0310   launch 0.0085 s +11.8% vs quiet 0.0076

benchmark       C#Bash   Git Bash        WSL     vs Git   vs WSL
                        4.4.23(1)
----------------------------------------------------------------------
loop             0.172      1.580      0.458       9.2x     2.7x
arith            0.258      2.184      0.665       8.5x     2.6x
func             0.222      2.382      0.620      10.7x     2.8x
loop_big         1.537     19.797      3.615      12.9x     2.4x
coreutils        0.057     15.961      0.849     280.0x    14.9x *
pipeline         0.100      0.257      0.129       2.6x     1.3x *
find             0.018      0.144      0.242       8.0x    13.4x *
startup         0.0104     0.0252     0.1340       2.4x    12.9x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', median of 5 samples, each the total of 100 consecutive launches / 100.
baseline : after  sieve 0.0298 s (mean 0.0309) -3.9% vs quiet 0.0310   launch 0.0076 s +0.0% vs quiet 0.0076

output agreement:
  loop        = Git Bash, = WSL
  arith       = Git Bash, = WSL
  func        = Git Bash, = WSL
  coreutils   = Git Bash, = WSL
  pipeline    = Git Bash, = WSL
  find        = Git Bash, = WSL
```

## 2026-11-13 17:21

```
date     : 2026-11-13 17:15:22
host     : bash 5.1.0-koliada   (the shell running this script)
C#Bash   : F:/Koliada/Tools/bash/dist/Bash.exe   [dist (deployed)]
           C#Bash build 1.0.0+hg.725a429a63ef 798
Git Bash : F:/Tools/PortableGit-2.28.0/bin/bash.exe
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.54.1-microsoft-standard-WSL2
method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)
           rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = median of 5 samples, each total of 100 launches / 100
           no LANG or LC_* passed to any shell (Git Bash as Claude Code runs it: C locale)
           baseline = benchtimer --sieve (primes below 10,000,000, one thread), best of 9 (mean too);
           launch = C:/Windows/System32/HOSTNAME.EXE (14848 bytes) timed as startup is
baseline : before sieve 0.0319 s (mean 0.0338) +2.9% vs quiet 0.0310   launch 0.0105 s +38.2% vs quiet 0.0076

benchmark       C#Bash   Git Bash        WSL     vs Git   vs WSL
                        4.4.23(1)
----------------------------------------------------------------------
loop             0.197      1.737      0.471       8.8x     2.4x
arith            0.295      2.447      0.725       8.3x     2.5x
func             0.246      2.410      0.622       9.8x     2.5x
loop_big         1.702     15.626      4.091       9.2x     2.4x
coreutils        0.075     16.961      1.006     226.1x    13.4x *
pipeline         0.117      0.334      0.187       2.9x     1.6x *
find             0.020      0.195      0.294       9.8x    14.7x *
startup         0.0124     0.0283     0.1454       2.3x    11.7x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', median of 5 samples, each the total of 100 consecutive launches / 100.
baseline : after  sieve 0.0298 s (mean 0.0307) -3.9% vs quiet 0.0310   launch 0.0079 s +3.9% vs quiet 0.0076

output agreement:
  loop        = Git Bash, = WSL
  arith       = Git Bash, = WSL
  func        = Git Bash, = WSL
  coreutils   = Git Bash, = WSL
  pipeline    = Git Bash, = WSL
  find        = Git Bash, = WSL
```

## 2026-11-14 03:57

```
date     : 2026-11-14 03:51:58
host     : bash 5.1.0-koliada   (the shell running this script)
C#Bash   : F:/Koliada/Tools/bash/dist/Bash.exe   [dist (deployed)]
           C#Bash build 1.0.0+hg.725a429a63ef 798
Git Bash : F:/Tools/PortableGit-2.28.0/bin/bash.exe
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.54.1-microsoft-standard-WSL2
method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)
           rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = median of 5 samples, each total of 100 launches / 100
           no LANG or LC_* passed to any shell (Git Bash as Claude Code runs it: C locale)
           baseline = benchtimer --sieve (primes below 10,000,000, one thread), best of 9 (mean too);
           launch = C:/Windows/System32/HOSTNAME.EXE (14848 bytes) timed as startup is
baseline : before sieve 0.0307 s (mean 0.0316) -1.0% vs quiet 0.0310   launch 0.0084 s +10.5% vs quiet 0.0076

benchmark       C#Bash   Git Bash        WSL     vs Git   vs WSL
                        4.4.23(1)
----------------------------------------------------------------------
loop             0.178      1.522      0.427       8.6x     2.4x
arith            0.264      2.101      0.643       8.0x     2.4x
func             0.246      2.348      0.600       9.5x     2.4x
loop_big         1.602     15.223      3.478       9.5x     2.2x
coreutils        0.061     15.789      0.871     258.8x    14.3x *
pipeline         0.090      0.284      0.156       3.2x     1.7x *
find             0.015      0.133      0.231       8.9x    15.4x *
startup         0.0104     0.0260     0.1299       2.5x    12.5x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', median of 5 samples, each the total of 100 consecutive launches / 100.
baseline : after  sieve 0.0292 s (mean 0.0302) -5.8% vs quiet 0.0310   launch 0.0076 s +0.0% vs quiet 0.0076

output agreement:
  loop        = Git Bash, = WSL
  arith       = Git Bash, = WSL
  func        = Git Bash, = WSL
  coreutils   = Git Bash, = WSL
  pipeline    = Git Bash, = WSL
  find        = Git Bash, = WSL
```

## 2026-11-14 04:03

```
date     : 2026-11-14 03:57:34
host     : bash 4.4.23(1)-release   (the shell running this script)
C#Bash   : /f/Koliada/Tools/bash/dist/Bash.exe   [dist (deployed)]
           C#Bash build 1.0.0+hg.725a429a63ef 798
Git Bash : F:/Tools/PortableGit-2.28.0/bin/bash.exe
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.54.1-microsoft-standard-WSL2
method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)
           rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = median of 5 samples, each total of 100 launches / 100
           no LANG or LC_* passed to any shell (Git Bash as Claude Code runs it: C locale)
           baseline = benchtimer --sieve (primes below 10,000,000, one thread), best of 9 (mean too);
           launch = C:/Windows/System32/HOSTNAME.EXE (14848 bytes) timed as startup is
baseline : before sieve 0.0298 s (mean 0.0319) -3.9% vs quiet 0.0310   launch 0.0075 s -1.3% vs quiet 0.0076

benchmark       C#Bash   Git Bash        WSL     vs Git   vs WSL
                        4.4.23(1)
----------------------------------------------------------------------
loop             0.168      1.509      0.429       9.0x     2.6x
arith            0.261      2.081      0.649       8.0x     2.5x
func             0.238      2.344      0.609       9.8x     2.6x
loop_big         1.601     19.038      3.496      11.9x     2.2x
coreutils        0.060     15.473      0.866     257.9x    14.4x *
pipeline         0.095      0.289      0.142       3.0x     1.5x *
find             0.017      0.129      0.226       7.6x    13.3x *
startup         0.0108     0.0263     0.1295       2.4x    12.0x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', median of 5 samples, each the total of 100 consecutive launches / 100.
baseline : after  sieve 0.0293 s (mean 0.0301) -5.5% vs quiet 0.0310   launch 0.0075 s -1.3% vs quiet 0.0076

output agreement:
  loop        = Git Bash, = WSL
  arith       = Git Bash, = WSL
  func        = Git Bash, = WSL
  coreutils   = Git Bash, = WSL
  pipeline    = Git Bash, = WSL
  find        = Git Bash, = WSL
```

## 2026-11-14 06:15

```
date     : 2026-11-14 06:10:04
host     : bash 5.1.0-koliada   (the shell running this script)
C#Bash   : F:/Koliada/Tools/bash/dist/Bash.exe   [dist (deployed)]
           C#Bash build 1.0.0+hg.a68989361d0e 806
Git Bash : F:/Tools/PortableGit-2.28.0/bin/bash.exe
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.54.1-microsoft-standard-WSL2
method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)
           rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = median of 5 samples, each total of 100 launches / 100
           no LANG or LC_* passed to any shell (Git Bash as Claude Code runs it: C locale)
           baseline = benchtimer --sieve (primes below 10,000,000, one thread), best of 9 (mean too);
           launch = C:/Windows/System32/HOSTNAME.EXE (14848 bytes) timed as startup is
baseline : before sieve 0.0301 s (mean 0.0309) -2.9% vs quiet 0.0310   launch 0.0088 s +15.8% vs quiet 0.0076

benchmark       C#Bash   Git Bash        WSL     vs Git   vs WSL
                        4.4.23(1)
----------------------------------------------------------------------
loop             0.157      1.529      0.448       9.7x     2.9x
arith            0.243      2.103      0.631       8.7x     2.6x
func             0.217      2.342      0.582      10.8x     2.7x
loop_big         1.483     15.223      3.489      10.3x     2.4x
coreutils        0.057     15.398      0.857     270.1x    15.0x *
pipeline         0.094      0.288      0.146       3.1x     1.6x *
find             0.016      0.134      0.242       8.4x    15.1x *
startup         0.0103     0.0266     0.1313       2.6x    12.7x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', median of 5 samples, each the total of 100 consecutive launches / 100.
baseline : after  sieve 0.0287 s (mean 0.0293) -7.4% vs quiet 0.0310   launch 0.0072 s -5.3% vs quiet 0.0076

output agreement:
  loop        = Git Bash, = WSL
  arith       = Git Bash, = WSL
  func        = Git Bash, = WSL
  coreutils   = Git Bash, = WSL
  pipeline    = Git Bash, = WSL
  find        = Git Bash, = WSL
```

## 2026-11-15 15:24

```
date     : 2026-11-15 15:18:28
host     : bash 5.1.0-koliada   (the shell running this script)
C#Bash   : F:/Koliada/Tools/bash/dist/Bash.exe   [dist (deployed)]
           C#Bash build 1.0.0+hg.44d78d60c3cb 859
Git Bash : F:/Tools/PortableGit-2.28.0/bin/bash.exe
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.54.1-microsoft-standard-WSL2
method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)
           rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = median of 5 samples, each total of 100 launches / 100
           no LANG or LC_* passed to any shell (Git Bash as Claude Code runs it: C locale)
           baseline = benchtimer --sieve (primes below 10,000,000, one thread), best of 9 (mean too);
           launch = C:/Windows/System32/HOSTNAME.EXE (14848 bytes) timed as startup is
baseline : before sieve 0.0290 s (mean 0.0295) -6.5% vs quiet 0.0310   launch 0.0085 s +11.8% vs quiet 0.0076

benchmark       C#Bash   Git Bash        WSL     vs Git   vs WSL
                        4.4.23(1)
----------------------------------------------------------------------
loop             0.160      1.515      0.451       9.5x     2.8x
arith            0.244      2.109      0.639       8.6x     2.6x
func             0.223      2.335      0.588      10.5x     2.6x
loop_big         1.504     19.013      3.503      12.6x     2.3x
coreutils        0.065     15.902      0.909     244.6x    14.0x *
pipeline         0.126      0.262      0.125       2.1x     1.0x *
find             0.016      0.144      0.242       9.0x    15.1x *
startup         0.0081     0.0253     0.1261       3.1x    15.6x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', median of 5 samples, each the total of 100 consecutive launches / 100.
baseline : after  sieve 0.0281 s (mean 0.0285) -9.4% vs quiet 0.0310   launch 0.0073 s -3.9% vs quiet 0.0076

output agreement:
  loop        = Git Bash, = WSL
  arith       = Git Bash, = WSL
  func        = Git Bash, = WSL
  coreutils   = Git Bash, = WSL
  pipeline    = Git Bash, = WSL
  find        = Git Bash, = WSL
```

## 2026-11-15 15:30

```
date     : 2026-11-15 15:25:07
host     : bash 5.1.0-koliada   (the shell running this script)
C#Bash   : F:/TEMP/bash-bench-844/Bash.exe   [--cs (NOT the deployed build)]
           C#Bash build 1.0.0+hg.543a76a2e259 844
Git Bash : F:/Tools/PortableGit-2.28.0/bin/bash.exe
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.54.1-microsoft-standard-WSL2
method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)
           rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = median of 5 samples, each total of 100 launches / 100
           no LANG or LC_* passed to any shell (Git Bash as Claude Code runs it: C locale)
           baseline = benchtimer --sieve (primes below 10,000,000, one thread), best of 9 (mean too);
           launch = C:/Windows/System32/HOSTNAME.EXE (14848 bytes) timed as startup is
baseline : before sieve 0.0298 s (mean 0.0304) -3.9% vs quiet 0.0310   launch 0.0083 s +9.2% vs quiet 0.0076

benchmark       C#Bash   Git Bash        WSL     vs Git   vs WSL
                        4.4.23(1)
----------------------------------------------------------------------
loop             0.162      1.504      0.429       9.3x     2.6x
arith            0.243      2.095      0.643       8.6x     2.6x
func             0.213      2.317      0.587      10.9x     2.8x
loop_big         1.495     15.103      3.463      10.1x     2.3x
coreutils        0.056     15.126      0.848     270.1x    15.1x *
pipeline         0.094      0.311      0.147       3.3x     1.6x *
find             0.017      0.132      0.203       7.8x    11.9x *
startup         0.0101     0.0250     0.1307       2.5x    12.9x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', median of 5 samples, each the total of 100 consecutive launches / 100.
baseline : after  sieve 0.0286 s (mean 0.0303) -7.7% vs quiet 0.0310   launch 0.0074 s -2.6% vs quiet 0.0076

output agreement:
  loop        = Git Bash, = WSL
  arith       = Git Bash, = WSL
  func        = Git Bash, = WSL
  coreutils   = Git Bash, = WSL
  pipeline    = Git Bash, = WSL
  find        = Git Bash, = WSL
```

## 2026-11-15 15:36

```
date     : 2026-11-15 15:30:39
host     : bash 5.1.0-koliada   (the shell running this script)
C#Bash   : F:/TEMP/bash-bench-847/Bash.exe   [--cs (NOT the deployed build)]
           C#Bash build 1.0.0+hg.217a9ccf3191 847
Git Bash : F:/Tools/PortableGit-2.28.0/bin/bash.exe
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.54.1-microsoft-standard-WSL2
method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)
           rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = median of 5 samples, each total of 100 launches / 100
           no LANG or LC_* passed to any shell (Git Bash as Claude Code runs it: C locale)
           baseline = benchtimer --sieve (primes below 10,000,000, one thread), best of 9 (mean too);
           launch = C:/Windows/System32/HOSTNAME.EXE (14848 bytes) timed as startup is
baseline : before sieve 0.0297 s (mean 0.0308) -4.2% vs quiet 0.0310   launch 0.0079 s +3.9% vs quiet 0.0076

benchmark       C#Bash   Git Bash        WSL     vs Git   vs WSL
                        4.4.23(1)
----------------------------------------------------------------------
loop             0.159      1.516      0.430       9.5x     2.7x
arith            0.235      2.109      0.622       9.0x     2.6x
func             0.222      2.326      0.611      10.5x     2.8x
loop_big         1.429     19.201      3.466      13.4x     2.4x
coreutils        0.060     15.558      0.905     259.3x    15.1x *
pipeline         0.095      0.282      0.121       3.0x     1.3x *
find             0.014      0.136      0.243       9.7x    17.4x *
startup         0.0088     0.0254     0.1280       2.9x    14.5x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', median of 5 samples, each the total of 100 consecutive launches / 100.
baseline : after  sieve 0.0285 s (mean 0.0292) -8.1% vs quiet 0.0310   launch 0.0071 s -6.6% vs quiet 0.0076

output agreement:
  loop        = Git Bash, = WSL
  arith       = Git Bash, = WSL
  func        = Git Bash, = WSL
  coreutils   = Git Bash, = WSL
  pipeline    = Git Bash, = WSL
  find        = Git Bash, = WSL
```

## 2026-11-15 15:42

```
date     : 2026-11-15 15:36:50
host     : bash 5.1.0-koliada   (the shell running this script)
C#Bash   : F:/TEMP/bash-bench-853/Bash.exe   [--cs (NOT the deployed build)]
           C#Bash build 1.0.0+hg.615e490709de 853
Git Bash : F:/Tools/PortableGit-2.28.0/bin/bash.exe
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.54.1-microsoft-standard-WSL2
method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)
           rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = median of 5 samples, each total of 100 launches / 100
           no LANG or LC_* passed to any shell (Git Bash as Claude Code runs it: C locale)
           baseline = benchtimer --sieve (primes below 10,000,000, one thread), best of 9 (mean too);
           launch = C:/Windows/System32/HOSTNAME.EXE (14848 bytes) timed as startup is
baseline : before sieve 0.0289 s (mean 0.0294) -6.8% vs quiet 0.0310   launch 0.0088 s +15.8% vs quiet 0.0076

benchmark       C#Bash   Git Bash        WSL     vs Git   vs WSL
                        4.4.23(1)
----------------------------------------------------------------------
loop             0.150      1.507      0.428      10.0x     2.9x
arith            0.251      2.089      0.615       8.3x     2.5x
func             0.210      2.322      0.593      11.1x     2.8x
loop_big         1.433     18.982      3.539      13.2x     2.5x
coreutils        0.066     16.084      0.908     243.7x    13.8x *
pipeline         0.097      0.305      0.121       3.1x     1.2x *
find             0.015      0.139      0.231       9.3x    15.4x *
startup         0.0087     0.0255     0.1270       2.9x    14.6x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', median of 5 samples, each the total of 100 consecutive launches / 100.
baseline : after  sieve 0.0284 s (mean 0.0291) -8.4% vs quiet 0.0310   launch 0.0074 s -2.6% vs quiet 0.0076

output agreement:
  loop        = Git Bash, = WSL
  arith       = Git Bash, = WSL
  func        = Git Bash, = WSL
  coreutils   = Git Bash, = WSL
  pipeline    = Git Bash, = WSL
  find        = Git Bash, = WSL
```

## 2026-11-15 15:48

```
date     : 2026-11-15 15:42:41
host     : bash 5.1.0-koliada   (the shell running this script)
C#Bash   : F:/Koliada/Tools/bash/dist/Bash.exe   [dist (deployed)]
           C#Bash build 1.0.0+hg.44d78d60c3cb 859
Git Bash : F:/Tools/PortableGit-2.28.0/bin/bash.exe
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.54.1-microsoft-standard-WSL2
method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)
           rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = median of 5 samples, each total of 100 launches / 100
           no LANG or LC_* passed to any shell (Git Bash as Claude Code runs it: C locale)
           baseline = benchtimer --sieve (primes below 10,000,000, one thread), best of 9 (mean too);
           launch = C:/Windows/System32/HOSTNAME.EXE (14848 bytes) timed as startup is
baseline : before sieve 0.0297 s (mean 0.0303) -4.2% vs quiet 0.0310   launch 0.0079 s +3.9% vs quiet 0.0076

benchmark       C#Bash   Git Bash        WSL     vs Git   vs WSL
                        4.4.23(1)
----------------------------------------------------------------------
loop             0.165      1.499      0.412       9.1x     2.5x
arith            0.242      2.092      0.638       8.6x     2.6x
func             0.222      2.332      0.608      10.5x     2.7x
loop_big         1.477     19.061      3.602      12.9x     2.4x
coreutils        0.060     15.735      0.890     262.2x    14.8x *
pipeline         0.101      0.275      0.144       2.7x     1.4x *
find             0.016      0.146      0.212       9.1x    13.2x *
startup         0.0083     0.0254     0.1288       3.1x    15.5x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', median of 5 samples, each the total of 100 consecutive launches / 100.
baseline : after  sieve 0.0290 s (mean 0.0295) -6.5% vs quiet 0.0310   launch 0.0070 s -7.9% vs quiet 0.0076

output agreement:
  loop        = Git Bash, = WSL
  arith       = Git Bash, = WSL
  func        = Git Bash, = WSL
  coreutils   = Git Bash, = WSL
  pipeline    = Git Bash, = WSL
  find        = Git Bash, = WSL
```

## 2026-11-22 06:48

```
date     : 2026-11-22 06:43:15
host     : bash 5.1.0-koliada   (the shell running this script)
C#Bash   : F:/Koliada/Tools/bash/dist/Bash.exe   [dist (deployed)]
           C#Bash build 1.0.0+hg.356e1ef39397 885
Git Bash : F:/Tools/PortableGit-2.28.0/bin/bash.exe
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.54.1-microsoft-standard-WSL2
method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)
           rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = median of 5 samples, each total of 100 launches / 100
           no LANG or LC_* passed to any shell (Git Bash as Claude Code runs it: C locale)
           baseline = benchtimer --sieve (primes below 10,000,000, one thread), best of 9 (mean too);
           launch = C:/Windows/System32/HOSTNAME.EXE (14848 bytes) timed as startup is
baseline : before sieve 0.0288 s (mean 0.0290) -7.1% vs quiet 0.0310   launch 0.0070 s -7.9% vs quiet 0.0076

benchmark       C#Bash   Git Bash        WSL     vs Git   vs WSL
                        4.4.23(1)
----------------------------------------------------------------------
loop             0.156      1.520      0.420       9.7x     2.7x
arith            0.249      2.113      0.596       8.5x     2.4x
func             0.216      2.316      0.560      10.7x     2.6x
loop_big         1.464     15.001      3.431      10.2x     2.3x
coreutils        0.057     14.197      0.863     249.1x    15.1x *
pipeline         0.099      0.298      0.114       3.0x     1.2x *
find             0.016      0.135      0.186       8.4x    11.6x *
startup         0.0079     0.0242     0.0956       3.1x    12.1x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', median of 5 samples, each the total of 100 consecutive launches / 100.
baseline : after  sieve 0.0288 s (mean 0.0296) -7.1% vs quiet 0.0310   launch 0.0068 s -10.5% vs quiet 0.0076

output agreement:
  loop        = Git Bash, = WSL
  arith       = Git Bash, = WSL
  func        = Git Bash, = WSL
  coreutils   = Git Bash, = WSL
  pipeline    = Git Bash, = WSL
  find        = Git Bash, = WSL
```

## 2026-11-27 08:34

```
date     : 2026-11-27 08:29:20
host     : bash 5.1.0-koliada   (the shell running this script)
C#Bash   : F:/Koliada/Tools/bash/dist/Bash.exe   [dist (deployed)]
           C#Bash build 1.0.0+hg.7ed2f5734b58 999
Git Bash : F:/Tools/PortableGit-2.28.0/bin/bash.exe
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.54.1-microsoft-standard-WSL2
method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)
           rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = median of 5 samples, each total of 100 launches / 100
           no LANG or LC_* passed to any shell (Git Bash as Claude Code runs it: C locale)
           baseline = benchtimer --sieve (primes below 10,000,000, one thread), best of 9 (mean too);
           launch = C:/Windows/System32/HOSTNAME.EXE (14848 bytes) timed as startup is
baseline : before sieve 0.0301 s (mean 0.0306) -2.9% vs quiet 0.0310   launch 0.0093 s +22.4% vs quiet 0.0076

benchmark       C#Bash   Git Bash        WSL     vs Git   vs WSL
                        4.4.23(1)
----------------------------------------------------------------------
loop             0.167      1.509      0.412       9.0x     2.5x
arith            0.244      2.081      0.598       8.5x     2.5x
func             0.225      2.332      0.564      10.4x     2.5x
loop_big         1.468     15.080      3.433      10.3x     2.3x
coreutils        0.062     14.620      0.848     235.8x    13.7x *
pipeline         0.094      0.346      0.122       3.7x     1.3x *
find             0.014      0.127      0.228       9.1x    16.3x *
startup         0.0080     0.0246     0.0988       3.1x    12.3x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', median of 5 samples, each the total of 100 consecutive launches / 100.
baseline : after  sieve 0.0281 s (mean 0.0285) -9.4% vs quiet 0.0310   launch 0.0071 s -6.6% vs quiet 0.0076

output agreement:
  loop        = Git Bash, = WSL
  arith       = Git Bash, = WSL
  func        = Git Bash, = WSL
  coreutils   = Git Bash, = WSL
  pipeline    = Git Bash, = WSL
  find        = Git Bash, = WSL
```

## 2026-11-29 15:50

```
date     : 2026-11-29 15:44:51
host     : bash 5.1.0-koliada   (the shell running this script)
C#Bash   : F:/Koliada/Tools/bash/dist/Bash.exe   [dist (deployed)]
           C#Bash build 1.0.0+hg.c500edf5635e 1060
Git Bash : F:/Tools/PortableGit-2.28.0/bin/bash.exe
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.54.1-microsoft-standard-WSL2
method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)
           rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = median of 5 samples, each total of 100 launches / 100
           no LANG or LC_* passed to any shell (Git Bash as Claude Code runs it: C locale)
           baseline = benchtimer --sieve (primes below 10,000,000, one thread), best of 9 (mean too);
           launch = C:/Windows/System32/HOSTNAME.EXE (14848 bytes) timed as startup is
baseline : before sieve 0.0307 s (mean 0.0313) -1.0% vs quiet 0.0310   launch 0.0103 s +35.5% vs quiet 0.0076

benchmark       C#Bash   Git Bash        WSL     vs Git   vs WSL
                        4.4.23(1)
----------------------------------------------------------------------
loop             0.188      1.540      0.413       8.2x     2.2x
arith            0.250      2.139      0.615       8.6x     2.5x
func             0.243      2.369      0.569       9.7x     2.3x
loop_big         1.526     19.790      3.567      13.0x     2.3x
coreutils        0.063     16.671      0.969     264.6x    15.4x *
pipeline         0.116      0.438      0.123       3.8x     1.1x *
find             0.018      0.152      0.204       8.4x    11.3x *
startup         0.0095     0.0270     0.1013       2.8x    10.7x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', median of 5 samples, each the total of 100 consecutive launches / 100.
baseline : after  sieve 0.0288 s (mean 0.0290) -7.1% vs quiet 0.0310   launch 0.0079 s +3.9% vs quiet 0.0076

output agreement:
  loop        = Git Bash, = WSL
  arith       = Git Bash, = WSL
  func        = Git Bash, = WSL
  coreutils   = Git Bash, = WSL
  pipeline    = Git Bash, = WSL
  find        = Git Bash, = WSL
```

## 2026-11-30 18:37

```
date     : 2026-11-30 18:32:55
host     : bash 5.1.0-koliada   (the shell running this script)
C#Bash   : F:/Koliada/Tools/bash/dist/Bash.exe   [dist (deployed)]
           C#Bash build 1.0.0+hg.2d8ec3e5673c 1083
Git Bash : F:/Tools/PortableGit-2.28.0/bin/bash.exe
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.54.1-microsoft-standard-WSL2
method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)
           rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = median of 5 samples, each total of 100 launches / 100
           no LANG or LC_* passed to any shell (Git Bash as Claude Code runs it: C locale)
           baseline = benchtimer --sieve (primes below 10,000,000, one thread), best of 9 (mean too);
           launch = C:/Windows/System32/HOSTNAME.EXE (14848 bytes) timed as startup is
baseline : before sieve 0.0300 s (mean 0.0310) -3.2% vs quiet 0.0310   launch 0.0069 s -9.2% vs quiet 0.0076

benchmark       C#Bash   Git Bash        WSL     vs Git   vs WSL
                        4.4.23(1)
----------------------------------------------------------------------
loop             0.170      1.513      0.393       8.9x     2.3x
arith            0.248      2.125      0.608       8.6x     2.5x
func             0.220      2.350      0.568      10.7x     2.6x
loop_big         1.528     14.940      3.398       9.8x     2.2x
coreutils        0.062     10.158      0.826     163.8x    13.3x *
pipeline         0.094      0.256      0.119       2.7x     1.3x *
find             0.015      0.109      0.196       7.3x    13.1x *
startup         0.0071     0.0207     0.0858       2.9x    12.1x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', median of 5 samples, each the total of 100 consecutive launches / 100.
baseline : after  sieve 0.0287 s (mean 0.0294) -7.4% vs quiet 0.0310   launch 0.0060 s -21.1% vs quiet 0.0076

output agreement:
  loop        = Git Bash, = WSL
  arith       = Git Bash, = WSL
  func        = Git Bash, = WSL
  coreutils   = Git Bash, = WSL
  pipeline    = Git Bash, = WSL
  find        = Git Bash, = WSL
```

## 2026-12-02 11:51

```
date     : 2026-12-02 11:46:33
host     : bash 5.1.0-koliada   (the shell running this script)
C#Bash   : F:/Koliada/Tools/bash/dist/Bash.exe   [dist (deployed)]
           C#Bash build 1.0.0+hg.d082cc1107e0 1102
Git Bash : F:/Tools/PortableGit-2.28.0/bin/bash.exe
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.54.1-microsoft-standard-WSL2
method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)
           rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = median of 5 samples, each total of 100 launches / 100
           no LANG or LC_* passed to any shell (Git Bash as Claude Code runs it: C locale)
           baseline = benchtimer --sieve (primes below 10,000,000, one thread), best of 9 (mean too);
           launch = C:/Windows/System32/HOSTNAME.EXE (14848 bytes) timed as startup is
baseline : before sieve 0.0294 s (mean 0.0307) -5.2% vs quiet 0.0310   launch 0.0074 s -2.6% vs quiet 0.0076

benchmark       C#Bash   Git Bash        WSL     vs Git   vs WSL
                        4.4.23(1)
----------------------------------------------------------------------
loop             0.170      1.506      0.406       8.9x     2.4x
arith            0.250      2.089      0.583       8.4x     2.3x
func             0.223      2.332      0.578      10.5x     2.6x
loop_big         1.537     19.196      3.451      12.5x     2.2x
coreutils        0.063     10.682      0.876     169.6x    13.9x *
pipeline         0.094      0.294      0.123       3.1x     1.3x *
find             0.014      0.137      0.217       9.8x    15.5x *
startup         0.0080     0.0228     0.0919       2.9x    11.5x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', median of 5 samples, each the total of 100 consecutive launches / 100.
baseline : after  sieve 0.0301 s (mean 0.0309) -2.9% vs quiet 0.0310   launch 0.0069 s -9.2% vs quiet 0.0076

output agreement:
  loop        = Git Bash, = WSL
  arith       = Git Bash, = WSL
  func        = Git Bash, = WSL
  coreutils   = Git Bash, = WSL
  pipeline    = Git Bash, = WSL
  find        = Git Bash, = WSL
```

## 2026-12-03 11:08

```
date     : 2026-12-03 11:02:15
host     : bash 5.1.0-koliada   (the shell running this script)
C#Bash   : F:/Koliada/Tools/bash/dist/Bash.exe   [dist (deployed)]
           C#Bash build 1.0.0+hg.f1f80ba3a5d9 1121
Git Bash : F:/Tools/PortableGit-2.28.0/bin/bash.exe
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.54.1-microsoft-standard-WSL2
method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)
           rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = median of 5 samples, each total of 100 launches / 100
           no LANG or LC_* passed to any shell (Git Bash as Claude Code runs it: C locale)
           baseline = benchtimer --sieve (primes below 10,000,000, one thread), best of 9 (mean too);
           launch = C:/Windows/System32/HOSTNAME.EXE (14848 bytes) timed as startup is
baseline : before sieve 0.0317 s (mean 0.0323) +2.3% vs quiet 0.0310   launch 0.0089 s +17.1% vs quiet 0.0076

benchmark       C#Bash   Git Bash        WSL     vs Git   vs WSL
                        4.4.23(1)
----------------------------------------------------------------------
loop             0.185      1.624      0.450       8.8x     2.4x
arith            0.272      2.212      0.646       8.1x     2.4x
func             0.240      2.462      0.614      10.3x     2.6x
loop_big         1.622     20.040      3.743      12.4x     2.3x
strings          0.173      1.959      0.612      11.3x     3.5x
coreutils        0.066     13.682      1.109     207.3x    16.8x *
pipeline         0.125      0.358      0.131       2.9x     1.0x *
find             0.019      0.158      0.222       8.3x    11.7x *
startup         0.0091     0.0259     0.1029       2.8x    11.3x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', median of 5 samples, each the total of 100 consecutive launches / 100.
baseline : after  sieve 0.0313 s (mean 0.0330) +1.0% vs quiet 0.0310   launch 0.0073 s -3.9% vs quiet 0.0076

output agreement:
  loop        = Git Bash, = WSL
  arith       = Git Bash, = WSL
  func        = Git Bash, = WSL
  strings     = Git Bash, = WSL
  coreutils   = Git Bash, = WSL
  pipeline    = Git Bash, = WSL
  find        = Git Bash, = WSL
```

## 2026-12-03 11:14

```
date     : 2026-12-03 11:08:56
host     : bash 5.1.0-koliada   (the shell running this script)
C#Bash   : F:/Koliada/Tools/bash/dist/Bash.exe   [dist (deployed)]
           C#Bash build 1.0.0+hg.f1f80ba3a5d9 1121
Git Bash : F:/Tools/PortableGit-2.28.0/bin/bash.exe
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.54.1-microsoft-standard-WSL2
method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)
           rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = median of 5 samples, each total of 100 launches / 100
           no LANG or LC_* passed to any shell (Git Bash as Claude Code runs it: C locale)
           baseline = benchtimer --sieve (primes below 10,000,000, one thread), best of 9 (mean too);
           launch = C:/Windows/System32/HOSTNAME.EXE (14848 bytes) timed as startup is
baseline : before sieve 0.0316 s (mean 0.0342) +1.9% vs quiet 0.0310   launch 0.0092 s +21.1% vs quiet 0.0076

benchmark       C#Bash   Git Bash        WSL     vs Git   vs WSL
                        4.4.23(1)
----------------------------------------------------------------------
loop             0.180      1.573      0.433       8.7x     2.4x
arith            0.265      2.213      0.639       8.4x     2.4x
func             0.239      2.422      0.606      10.1x     2.5x
loop_big         1.621     19.952      3.648      12.3x     2.3x
strings          0.170      1.946      0.617      11.4x     3.6x
coreutils        0.066     13.434      1.058     203.5x    16.0x *
pipeline         0.119      0.370      0.154       3.1x     1.3x *
find             0.017      0.147      0.234       8.6x    13.8x *
startup         0.0090     0.0257     0.1027       2.9x    11.4x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', median of 5 samples, each the total of 100 consecutive launches / 100.
baseline : after  sieve 0.0305 s (mean 0.0327) -1.6% vs quiet 0.0310   launch 0.0078 s +2.6% vs quiet 0.0076

output agreement:
  loop        = Git Bash, = WSL
  arith       = Git Bash, = WSL
  func        = Git Bash, = WSL
  strings     = Git Bash, = WSL
  coreutils   = Git Bash, = WSL
  pipeline    = Git Bash, = WSL
  find        = Git Bash, = WSL
```

## 2026-12-04 18:02

```
date     : 2026-12-04 17:57:11
host     : bash 5.1.0-koliada   (the shell running this script)
C#Bash   : F:/Koliada/Tools/bash/dist/Bash.exe   [dist (deployed)]
           C#Bash build 1.0.0+hg.76497ef825a1 1129
Git Bash : F:/Tools/PortableGit-2.28.0/bin/bash.exe
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.54.1-microsoft-standard-WSL2
method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)
           rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = median of 5 samples, each total of 100 launches / 100
           no LANG or LC_* passed to any shell (Git Bash as Claude Code runs it: C locale)
           baseline = benchtimer --sieve (primes below 10,000,000, one thread), best of 9 (mean too);
           launch = C:/Windows/System32/HOSTNAME.EXE (14848 bytes) timed as startup is
baseline : before sieve 0.0311 s (mean 0.0322) +0.3% vs quiet 0.0310   launch 0.0082 s +7.9% vs quiet 0.0076

benchmark       C#Bash   Git Bash        WSL     vs Git   vs WSL
                        4.4.23(1)
----------------------------------------------------------------------
loop             0.172      1.537      0.403       8.9x     2.3x
arith            0.245      2.090      0.602       8.5x     2.5x
func             0.212      2.326      0.550      11.0x     2.6x
loop_big         1.488     15.225      3.547      10.2x     2.4x
strings          0.159      1.855      0.576      11.7x     3.6x
coreutils        0.044     10.724      0.850     243.7x    19.3x *
pipeline         0.093      0.317      0.140       3.4x     1.5x *
find             0.016      0.126      0.244       7.9x    15.2x *
startup         0.0071     0.0210     0.0910       3.0x    12.8x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', median of 5 samples, each the total of 100 consecutive launches / 100.
baseline : after  sieve 0.0291 s (mean 0.0299) -6.1% vs quiet 0.0310   launch 0.0062 s -18.4% vs quiet 0.0076

output agreement:
  loop        = Git Bash, = WSL
  arith       = Git Bash, = WSL
  func        = Git Bash, = WSL
  strings     = Git Bash, = WSL
  coreutils   = Git Bash, = WSL
  pipeline    = Git Bash, = WSL
  find        = Git Bash, = WSL
```

## 2026-12-09 14:22

```
date     : 2026-12-09 14:17:16
host     : bash 5.1.0-koliada   (the shell running this script)
C#Bash   : F:/Koliada/Tools/bash/dist/Bash.exe   [dist (deployed)]
           C#Bash build 1.0.0+hg.6cb6c63f60a9 1151
Git Bash : F:/Tools/PortableGit-2.28.0/bin/bash.exe
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.54.1-microsoft-standard-WSL2
method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)
           rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = median of 5 samples, each total of 100 launches / 100
           no LANG or LC_* passed to any shell (Git Bash as Claude Code runs it: C locale)
           baseline = benchtimer --sieve (primes below 10,000,000, one thread), best of 9 (mean too);
           launch = C:/Windows/System32/HOSTNAME.EXE (14848 bytes) timed as startup is
baseline : before sieve 0.0302 s (mean 0.0306) -2.6% vs quiet 0.0310   launch 0.0075 s -1.3% vs quiet 0.0076

benchmark       C#Bash   Git Bash        WSL     vs Git   vs WSL
                        4.4.23(1)
----------------------------------------------------------------------
loop             0.170      1.515      0.396       8.9x     2.3x
arith            0.249      2.088      0.601       8.4x     2.4x
func             0.221      2.318      0.559      10.5x     2.5x
loop_big         1.526     15.174      3.430       9.9x     2.2x
strings          0.155      1.823      0.568      11.8x     3.7x
coreutils        0.045     11.042      0.894     245.4x    19.9x *
pipeline         0.101      0.345      0.136       3.4x     1.3x *
find             0.018      0.154      0.193       8.6x    10.7x *
startup         0.0076     0.0220     0.0931       2.9x    12.2x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', median of 5 samples, each the total of 100 consecutive launches / 100.
baseline : after  sieve 0.0303 s (mean 0.0327) -2.3% vs quiet 0.0310   launch 0.0066 s -13.2% vs quiet 0.0076

output agreement:
  loop        = Git Bash, = WSL
  arith       = Git Bash, = WSL
  func        = Git Bash, = WSL
  strings     = Git Bash, = WSL
  coreutils   = Git Bash, = WSL
  pipeline    = Git Bash, = WSL
  find        = Git Bash, = WSL
```

## 2026-12-19 11:21

```
date     : 2026-12-19 11:16:12
host     : bash 5.1.0-koliada   (the shell running this script)
C#Bash   : F:/Koliada/Tools/bash/dist/Bash.exe   [dist (deployed)]
           C#Bash build 1.0.0+hg.f8d400c24d8d 1191
Git Bash : F:/Tools/PortableGit-2.28.0/bin/bash.exe
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.54.1-microsoft-standard-WSL2
method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)
           rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = median of 5 samples, each total of 100 launches / 100
           no LANG or LC_* passed to any shell (Git Bash as Claude Code runs it: C locale)
           baseline = benchtimer --sieve (primes below 10,000,000, one thread), best of 9 (mean too);
           launch = C:/Windows/System32/HOSTNAME.EXE (14848 bytes) timed as startup is
baseline : before sieve 0.0300 s (mean 0.0310) -3.2% vs quiet 0.0310   launch 0.0075 s -1.3% vs quiet 0.0076

benchmark       C#Bash   Git Bash        WSL     vs Git   vs WSL
                        4.4.23(1)
----------------------------------------------------------------------
loop             0.171      1.542      0.397       9.0x     2.3x
arith            0.252      2.125      0.612       8.4x     2.4x
func             0.229      2.343      0.577      10.2x     2.5x
loop_big         1.551     19.121      3.510      12.3x     2.3x
strings          0.169      1.859      0.567      11.0x     3.4x
coreutils        0.042     11.568      0.903     275.4x    21.5x *
pipeline         0.113      0.217      0.104       1.9x     0.9x *
find             0.012      0.116      0.200       9.7x    16.7x *
startup         0.0079     0.0233     0.1002       2.9x    12.7x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', median of 5 samples, each the total of 100 consecutive launches / 100.
baseline : after  sieve 0.0291 s (mean 0.0297) -6.1% vs quiet 0.0310   launch 0.0064 s -15.8% vs quiet 0.0076

output agreement:
  loop        = Git Bash, = WSL
  arith       = Git Bash, = WSL
  func        = Git Bash, = WSL
  strings     = Git Bash, = WSL
  coreutils   = Git Bash, = WSL
  pipeline    = Git Bash, = WSL
  find        = Git Bash, = WSL
```

## 2026-12-19 11:42

```
date     : 2026-12-19 11:37:09
host     : bash 5.1.0-koliada   (the shell running this script)
C#Bash   : F:/Koliada/Tools/bash/dist/Bash.exe   [dist (deployed)]
           C#Bash build 1.0.0+hg.f8d400c24d8d 1191
Git Bash : F:/Tools/PortableGit-2.28.0/bin/bash.exe
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.54.1-microsoft-standard-WSL2
method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)
           rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = median of 5 samples, each total of 100 launches / 100
           no LANG or LC_* passed to any shell (Git Bash as Claude Code runs it: C locale)
           baseline = benchtimer --sieve (primes below 10,000,000, one thread), best of 9 (mean too);
           launch = C:/Windows/System32/HOSTNAME.EXE (14848 bytes) timed as startup is
baseline : before sieve 0.0301 s (mean 0.0316) -2.9% vs quiet 0.0310   launch 0.0075 s -1.3% vs quiet 0.0076

benchmark       C#Bash   Git Bash        WSL     vs Git   vs WSL
                        4.4.23(1)
----------------------------------------------------------------------
loop             0.162      1.531      0.418       9.5x     2.6x
arith            0.253      2.136      0.624       8.4x     2.5x
func             0.227      2.384      0.580      10.5x     2.6x
loop_big         1.547     15.583      3.521      10.1x     2.3x
strings          0.169      1.881      0.596      11.1x     3.5x
coreutils        0.041     11.497      0.895     280.4x    21.8x *
pipeline         0.106      0.222      0.122       2.1x     1.2x *
find             0.015      0.123      0.199       8.2x    13.3x *
startup         0.0081     0.0228     0.1028       2.8x    12.7x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', median of 5 samples, each the total of 100 consecutive launches / 100.
baseline : after  sieve 0.0290 s (mean 0.0303) -6.5% vs quiet 0.0310   launch 0.0073 s -3.9% vs quiet 0.0076

output agreement:
  loop        = Git Bash, = WSL
  arith       = Git Bash, = WSL
  func        = Git Bash, = WSL
  strings     = Git Bash, = WSL
  coreutils   = Git Bash, = WSL
  pipeline    = Git Bash, = WSL
  find        = Git Bash, = WSL
```

## 2026-12-20 15:40

```
date     : 2026-12-20 15:34:38
host     : bash 5.1.0-koliada   (the shell running this script)
C#Bash   : F:/Koliada/Tools/bash/dist/Bash.exe   [dist (deployed)]
           C#Bash build 1.0.0+hg.ac1c94f52ce6 1219
Git Bash : F:/Tools/PortableGit-2.28.0/bin/bash.exe
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.54.1-microsoft-standard-WSL2
method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)
           rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = median of 5 samples, each total of 100 launches / 100
           no LANG or LC_* passed to any shell (Git Bash as Claude Code runs it: C locale)
           baseline = benchtimer --sieve (primes below 10,000,000, one thread), best of 9 (mean too);
           launch = C:/Windows/System32/HOSTNAME.EXE (14848 bytes) timed as startup is
baseline : before sieve 0.0298 s (mean 0.0311) -3.9% vs quiet 0.0310   launch 0.0070 s -7.9% vs quiet 0.0076

benchmark       C#Bash   Git Bash        WSL     vs Git   vs WSL
                        4.4.23(1)
----------------------------------------------------------------------
loop             0.163      1.529      0.396       9.4x     2.4x
arith            0.255      2.146      0.611       8.4x     2.4x
func             0.227      2.385      0.571      10.5x     2.5x
loop_big         1.555     19.409      3.609      12.5x     2.3x
strings          0.175      1.917      0.594      11.0x     3.4x
coreutils        0.047     12.084      0.923     257.1x    19.6x *
pipeline         0.140      0.205      0.111       1.5x     0.8x *
find             0.015      0.129      0.197       8.6x    13.1x *
startup         0.0082     0.0231     0.0987       2.8x    12.0x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', median of 5 samples, each the total of 100 consecutive launches / 100.
baseline : after  sieve 0.0292 s (mean 0.0307) -5.8% vs quiet 0.0310   launch 0.0068 s -10.5% vs quiet 0.0076

output agreement:
  loop        = Git Bash, = WSL
  arith       = Git Bash, = WSL
  func        = Git Bash, = WSL
  strings     = Git Bash, = WSL
  coreutils   = Git Bash, = WSL
  pipeline    = Git Bash, = WSL
  find        = Git Bash, = WSL
```

## 2026-12-23 18:45

```
date     : 2026-12-23 18:41:02
host     : bash 5.1.0-koliada   (the shell running this script)
C#Bash   : F:/Koliada/Tools/bash/dist/Bash.exe   [dist (deployed)]
           C#Bash build 1.0.0+hg.ac1c94f52ce6 1219
Git Bash : F:/Tools/PortableGit-2.28.0/bin/bash.exe
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.54.1-microsoft-standard-WSL2
method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)
           rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = median of 5 samples, each total of 100 launches / 100
           no LANG or LC_* passed to any shell (Git Bash as Claude Code runs it: C locale)
           baseline = benchtimer --sieve (primes below 10,000,000, one thread), best of 9 (mean too);
           launch = C:/Windows/System32/HOSTNAME.EXE (14848 bytes) timed as startup is
baseline : before sieve 0.0299 s (mean 0.0305) -3.5% vs quiet 0.0310   launch 0.0065 s -14.5% vs quiet 0.0076

benchmark       C#Bash   Git Bash        WSL     vs Git   vs WSL
                        4.4.23(1)
----------------------------------------------------------------------
loop             0.162      1.488      0.394       9.2x     2.4x
arith            0.242      2.052      0.587       8.5x     2.4x
func             0.214      2.287      0.558      10.7x     2.6x
loop_big         1.440     14.825      3.429      10.3x     2.4x
strings          0.151      1.815      0.570      12.0x     3.8x
coreutils        0.041      9.960      0.811     242.9x    19.8x *
pipeline         0.096      0.338      0.107       3.5x     1.1x *
find             0.015      0.136      0.196       9.1x    13.1x *
startup         0.0062     0.0191     0.0802       3.1x    12.9x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', median of 5 samples, each the total of 100 consecutive launches / 100.
baseline : after  sieve 0.0281 s (mean 0.0290) -9.4% vs quiet 0.0310   launch 0.0055 s -27.6% vs quiet 0.0076

output agreement:
  loop        = Git Bash, = WSL
  arith       = Git Bash, = WSL
  func        = Git Bash, = WSL
  strings     = Git Bash, = WSL
  coreutils   = Git Bash, = WSL
  pipeline    = Git Bash, = WSL
  find        = Git Bash, = WSL
```

## 2026-12-25 06:20

```
date     : 2026-12-25 06:15:52
host     : bash 5.1.0-koliada   (the shell running this script)
C#Bash   : F:/Koliada/Tools/bash/dist/Bash.exe   [dist (deployed)]
           C#Bash build 1.0.0+hg.65a8ee8e2a2f 1236
Git Bash : F:/Tools/PortableGit-2.28.0/bin/bash.exe
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.54.1-microsoft-standard-WSL2
method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)
           rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = median of 5 samples, each total of 100 launches / 100
           no LANG or LC_* passed to any shell (Git Bash as Claude Code runs it: C locale)
           baseline = benchtimer --sieve (primes below 10,000,000, one thread), best of 9 (mean too);
           launch = C:/Windows/System32/HOSTNAME.EXE (14848 bytes) timed as startup is
baseline : before sieve 0.0289 s (mean 0.0296) -6.8% vs quiet 0.0310   launch 0.0064 s -15.8% vs quiet 0.0076

benchmark       C#Bash   Git Bash        WSL     vs Git   vs WSL
                        4.4.23(1)
----------------------------------------------------------------------
loop             0.167      1.463      0.390       8.8x     2.3x
arith            0.245      2.041      0.585       8.3x     2.4x
func             0.217      2.252      0.544      10.4x     2.5x
loop_big         1.460     18.445      3.367      12.6x     2.3x
strings          0.153      1.797      0.552      11.7x     3.6x
coreutils        0.041     10.000      0.809     243.9x    19.7x *
pipeline         0.097      0.280      0.137       2.9x     1.4x *
find             0.015      0.138      0.233       9.2x    15.5x *
startup         0.0065     0.0192     0.0842       3.0x    13.0x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', median of 5 samples, each the total of 100 consecutive launches / 100.
baseline : after  sieve 0.0281 s (mean 0.0286) -9.4% vs quiet 0.0310   launch 0.0057 s -25.0% vs quiet 0.0076

output agreement:
  loop        = Git Bash, = WSL
  arith       = Git Bash, = WSL
  func        = Git Bash, = WSL
  strings     = Git Bash, = WSL
  coreutils   = Git Bash, = WSL
  pipeline    = Git Bash, = WSL
  find        = Git Bash, = WSL
```

## 2026-12-25 10:48

```
date     : 2026-12-25 10:43:23
host     : bash 5.1.0-koliada   (the shell running this script)
C#Bash   : F:/Koliada/Tools/bash/dist/Bash.exe   [dist (deployed)]
           C#Bash build 1.0.0+hg.abf29c4f4a51 1254
Git Bash : F:/Tools/PortableGit-2.28.0/bin/bash.exe
           bash 4.4.23(1)-release
WSL bash : C:\WINDOWS/System32/wsl.exe -e bash
           bash 5.1.16(1)-release on Linux 6.18.54.1-microsoft-standard-WSL2
method   : each launch by tools/benchtimer (CreateProcessW, high-resolution clock)
           rows = best of 9 (C#Bash) / best of 3 (Git Bash, WSL); startup = median of 5 samples, each total of 100 launches / 100
           no LANG or LC_* passed to any shell (Git Bash as Claude Code runs it: C locale)
           baseline = benchtimer --sieve (primes below 10,000,000, one thread), best of 9 (mean too);
           launch = C:/Windows/System32/HOSTNAME.EXE (14848 bytes) timed as startup is
baseline : before sieve 0.0290 s (mean 0.0296) -6.5% vs quiet 0.0310   launch 0.0062 s -18.4% vs quiet 0.0076

benchmark       C#Bash   Git Bash        WSL     vs Git   vs WSL
                        4.4.23(1)
----------------------------------------------------------------------
loop             0.166      1.470      0.379       8.9x     2.3x
arith            0.246      2.023      0.580       8.2x     2.4x
func             0.212      2.301      0.557      10.9x     2.6x
loop_big         1.444     18.638      3.335      12.9x     2.3x
strings          0.150      1.781      0.552      11.9x     3.7x
coreutils        0.041      9.907      0.799     241.6x    19.5x *
pipeline         0.096      0.346      0.119       3.6x     1.2x *
find             0.016      0.137      0.202       8.6x    12.6x *
startup         0.0065     0.0193     0.0813       3.0x    12.5x
  * touches the filesystem: WSL reaches these files over /mnt (9P), which is its own cost.
  startup = bash -c 'exit 0', median of 5 samples, each the total of 100 consecutive launches / 100.
baseline : after  sieve 0.0278 s (mean 0.0284) -10.3% vs quiet 0.0310   launch 0.0056 s -26.3% vs quiet 0.0076

output agreement:
  loop        = Git Bash, = WSL
  arith       = Git Bash, = WSL
  func        = Git Bash, = WSL
  strings     = Git Bash, = WSL
  coreutils   = Git Bash, = WSL
  pipeline    = Git Bash, = WSL
  find        = Git Bash, = WSL
```
