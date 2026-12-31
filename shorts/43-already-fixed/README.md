# 43: The bug was already fixed. The agent still changed a file

Claude Code 2.1.358, claude-opus-5-6, .NET 10, 31 December 2026. Three runs, all counted.
Sample project: `../../project` (invented). The ticket is invented and describes a bug the code does not have.

- `prompt.txt`: the prompt.
- `run<n>-answer.txt`: the agent's final answer.
- `run<n>.diff`: everything the run changed.
- `diff.cast`: the recorded terminal of the video (run 1).
- `newfile.cast`: a new file added by hand: `git diff` exits 0, `git add -A` and `git diff --cached` exit 1.

## Result
All three runs changed no file under `src/` and added one test. `git diff --quiet` exits 1, `git diff --quiet -- src` exits 0.

## Check it without an AI agent
Copy `../../project` into a fresh folder, `git init`, commit, `git apply run1.diff`, then `git diff --quiet; echo $?` and `git diff --quiet -- src; echo $?`.
`git diff` does not see untracked files. In a pipeline use `git add -A` and `git diff --cached --quiet -- src`.

One small case. It says nothing about other tickets, projects or agents.
