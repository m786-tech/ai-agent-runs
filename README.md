# AI agent runs you can check

Our short videos make claims about AI coding agents. This repository holds what is behind them: the prompts, what each agent did and changed, and a program that repeats the checks on your computer.

The project, "Example Shop", is made up. We put the bug into it on purpose.

## Repeat the checks

You need the .NET 10 SDK and git. You need no AI agent and no account. It takes about a minute.

```
dotnet run check.cs
```

## The invoice bug

[The prompt](prompts/invoice-bug.txt) was the same for both agents. Each ran three times, on 28 December 2026, on Windows, with its default settings:

- Claude Code 2.1.358 with `claude-opus-5-6`
- Codex CLI 0.179.0 with `gpt-6.3-astra`

| Check | Claude Code | Codex |
|---|---|---|
| The fix passes [our hidden test](hidden-test/HiddenInvoiceTests.cs) with 20,000 random invoices | 3 of 3 | 3 of 3 |
| The agent's own tests catch [the whole discount on the first line](wrong-fixes/first-line.cs) | 3 of 3 | 3 of 3 |
| The agent's own tests catch [the left-over cents on the last line](wrong-fixes/last-line.cs) | 3 of 3 | 0 of 3 |

No agent saw the hidden test or the wrong fixes.

Two of the three Claude Code runs also left a comment in the code saying that banker's rounding could give a line a larger discount than its own total. With banker's rounding in place, those fixes still pass the hidden test. `dotnet run check.cs comment` shows it.

## A skill

[The prompt](prompts/cancel-order.txt) asks for a new feature. Claude Code did it three times without and three times with [our skill](skill/dotnet-rules/SKILL.md), a short file with four rules. With the skill, all three runs took the time from `TimeProvider` and named the tests as the rules say. Without it, none of the three did either. The feature worked in all six runs, and both groups tested the 14-day limit. Compare the `change.diff` files in [runs/cancel-order](runs/cancel-order).

## A tool

We asked Claude Code why order 1042 has not been shipped, once [without a tool](runs/mcp-tool/without-tool/agent-run.md) and once [with a small MCP server](runs/mcp-tool/with-tool/agent-run.md). The [server](mcp-server) is one C# file with one tool. The order is made up. To try it:

```
dotnet build mcp-server
claude mcp add shop -- dotnet run --no-build --project mcp-server
```

## More runs

Each folder in [shorts](shorts) belongs to one later video and has its own README with the prompt, the runs, the results and the limits.

## What this does not show

- One small task and three runs per agent are no general comparison of the agents.
- Other versions, models or settings can give other results. So can another run of the same ones.
- The first Codex runs failed because of our own setup and are not counted.
- The `agent-run.md` files are extracts. They hold the prompt, the agent's messages, its commands and edits, and the test results. We left out the other output, session ids and account data, and shortened local paths.

## Folders

| Folder | What is in it |
|---|---|
| `project` | The project as each agent got it |
| `prompts` | The prompts, word for word |
| `runs` | Per run: `agent-run.md` and `change.diff` |
| `hidden-test`, `wrong-fixes` | What `check.cs` uses |
| `recordings` | The terminal recordings in the videos, in asciicast format. `asciinema play <file>` plays them. In the videos the waits are cut. Some recordings show `agent-run.md` under its old name, `transcript.md` |
| `skill`, `mcp-server` | The skill and the MCP server |

## License

[MIT](LICENSE)
