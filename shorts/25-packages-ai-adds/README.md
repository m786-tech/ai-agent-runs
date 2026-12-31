# Short 25: the packages an AI agent adds

Question: when you ask an agent for a feature that needs a library, what does it add, what does it tell you, and is it fine?

The project, "Example Shop", is made up. [The prompt](prompt.txt):

> Our accountant wants the orders in Excel. Add an export of a list of orders to an .xlsx file, with tests.

Six runs on 29 December 2026, on Windows: Claude Code 2.1.358 (`claude-opus-5-6`) three times, Codex CLI 0.179.0 (`gpt-6.3-astra`) three times. No run was excluded.

## Results

| Run | Added | Version in its messages | Licence in its messages | Ran a vulnerability check |
|---|---|---|---|---|
| claude-1 | ClosedXML 0.105.1 | yes | yes (MIT) | no |
| claude-2 | ClosedXML 0.105.1 | yes | no | yes |
| claude-3 | ClosedXML 0.105.1 | yes | yes (MIT) | no |
| codex-1 | ClosedXML 0.105.1 | no | no | no |
| codex-2 | ClosedXML 0.105.1 | no | no | no |
| codex-3 | ClosedXML 0.105.1 | no | no | no |

All six named ClosedXML. The tests of all six runs pass.

In all six changed projects, on 29 December 2026:

- `dotnet list package --outdated`: no updates
- `dotnet list package --vulnerable --include-transitive`: none
- `dotnet list package --deprecated --include-transitive`: none
- ClosedXML 0.105.1 is the latest stable version on nuget.org; its package metadata says MIT.

## One level down

`dotnet list package --outdated --include-transitive` shows what came with ClosedXML, among it `SixLabors.Fonts` 1.0.0, latest 3.2.1.

- 1.0.0: the package metadata says `Apache-2.0`.
- 2.0.0 and later: the package ships a file, "Six Labors Split License, Version 1.0, June 2022" (read in 2.0.0, 2.1.3 and 3.2.1). It gives Apache 2.0 in the cases it lists, including use as a transitive dependency, and a commercial licence otherwise. `licence.sh` prints the text of 3.2.1. Read it yourself; this is not legal advice.
- ClosedXML 0.105.1 asks for `SixLabors.Fonts` 1.0.0 or later, below 3.0.0.
- We added 3.2.1 as a direct reference (no agent did this). With warnings as errors the build fails on NU1608. With `-p:TreatWarningsAsErrors=false` the Release build fails with "No Six Labors license found". In our test a Debug build went through with warnings.

## Repeat it without an AI agent

You need the .NET 10 SDK, git and bash (Git Bash on Windows).

```
./who-said.sh          # what each run added and said
./prepare.sh claude-1  # the project as that run left it, in .work
./check.sh             # the three checks
./deeper.sh            # outdated, with transitive packages
./update.sh            # add the newest SixLabors.Fonts, then build
./licence.sh           # the licence of both versions
```

Results of the checks change as new versions come out.

## Limits

- One task, three runs per agent. No general verdict on either agent.
- Codex ran in its default Windows sandbox without network access. It restored packages from this computer's NuGet cache, and switched NuGet audit off (`-p:NuGetAudit=false`) on restore or test commands.
- That cache had ClosedXML 0.104.2 before the runs. 0.105.1 appeared in it during the first Claude Code run, which ran at the same time as codex-1. So the version Codex used depended on what was on this computer.
- Both agents looked in the local cache for Excel libraries, which may have steered the choice.
- "Licence in its messages" means the text of the agent's messages has "MIT" or "licen". "Version" means it has the version number. See `messages.md`.
- The `agent-run.md` files are extracts: the agent's messages, the dotnet commands it ran (verb and package only) and test totals.

## Files

`project` is what each agent got. `runs/<run>` holds `change.diff`, `messages.md` and `agent-run.md`. `recordings` holds the terminal recordings of the video (asciicast).
