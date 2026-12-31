# 39: git add ends with exit code 0, and a folder is missing

On Linux, a folder the user may not open gives `warning: could not open directory ...`
from `git add -A` and `git status`. Both still end with exit code 0, and the commit
goes through without what is in the folder. git 2.43.0, Ubuntu 24.04, 31 December 2026.

- `git.cast`: the recording. A container running as root wrote `sales-reports-q4/`
  with `umask 077` into a volume that the recorded user works in.
- `reproduce.sh`: repeats it without Docker (run it as a normal user, not root).
  Its output is `reproduce.log`.
- `check.sh`: fails when git prints that warning.

Limits: git does warn; the point is the exit code. A single unreadable *file* is
different: `git add` fails with exit code 128. A folder that is gitignored is not
reported. Other git versions were not tried.
