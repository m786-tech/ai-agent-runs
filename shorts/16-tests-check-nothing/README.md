# 100% line coverage. Do the tests check anything?

We asked two AI agents for unit tests with 100% line coverage of [one small C# class](project/src/Shop/Shipping.cs). Then [Stryker.NET](https://stryker-mutator.io/docs/stryker-net/introduction/) broke the class on purpose, one change at a time, and ran their tests against every change.

The project, "Example Shop", is made up. 29 December 2026, Windows, .NET SDK 10.0.401, Stryker.NET 5.2.0, default agent settings.

- Claude Code 2.1.358, `claude-opus-5-6`
- Codex CLI 0.179.0, `gpt-6.3-astra`

## Results

[The prompt](prompt.txt), three runs per agent, each in a fresh copy of the project.

| Run | Tests | Lines covered | Breaks | Caught | Survived |
|---|---|---|---|---|---|
| claude-code-1, 2, 3 | 17 each | 9 of 9 | 22 | 21 | 1 |
| codex-1, 2, 3 | 12 each | 9 of 9 | 22 | 21 | 1 |

The survivor was the same in all six: line 15, `weightKg > 5` became `weightKg >= 5`. The two versions give the same price for every weight, because at exactly 5 kg the surcharge is `Ceiling(0) * 0.80`, which is 0. No test can tell them apart.

We then gave the survivor to Claude Code with [a second prompt](prompt-survivor.txt), three runs, each on the tests of one of its first runs. All three answered that no test can kill it and changed no file. The score stayed 21 of 22. The answers: [1](runs/survivor-1/answer.md), [2](runs/survivor-2/answer.md), [3](runs/survivor-3/answer.md).

That is nine agent runs. All nine are counted.

## Check it yourself

You need the .NET 10 SDK. No AI agent and no account. NuGet downloads packages on the first run.

```
dotnet run check.cs
```

It prints the line coverage and the Stryker.NET result for the tests of each run, and compares `> 5` with `>= 5` on every weight from 0.01 to 30 kg. Stryker takes a few minutes. It works on copies in your temp folder.

To break the code by hand, copy `runs/claude-code-1/ShippingTests.cs` to `project/tests/Shop.Tests/`, change a comparison in `Shipping.cs` and run `sh test.sh` in `project`.

`check.cs` gives Stryker the MSBuild of the .NET SDK. On our computer, Stryker picked the one of the Visual Studio Build Tools and could not analyse the project.

## What this does not show

- One class of a few lines, with its rules written in a comment above it. Code with more states, dependencies or unwritten rules can give other results.
- "22 breaks" are the changes Stryker.NET 5.2.0 made and tested. It made 23 and skipped one. Other kinds of mistakes, such as another price or limit, are not among them all.
- Three runs per agent are no comparison of the agents.
- The survivor prompt was run with Claude Code only.

## Folders

| Folder | What is in it |
|---|---|
| `project` | The class and the empty test project, as the agents got it (`test.sh` was added afterwards) |
| `runs` | Per run: `agent-run.md`; for the first six also `ShippingTests.cs` and `change.diff`; for the survivor runs `answer.md` |
| `recordings` | The terminal recordings in the video, asciicast format. In the video the waits are cut |

The `agent-run.md` files are extracts: the prompt, the agent's messages, its commands and the test result lines. Local paths are shortened. For the survivor prompt the project also held a Stryker tool manifest and a one-line setting for the MSBuild path.
