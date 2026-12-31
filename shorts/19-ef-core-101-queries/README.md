# One line of EF Core, 101 queries

The order list page of an invented shop (ASP.NET Core Razor Pages, EF Core 10, SQLite) lists 100 orders and runs 101 SQL commands. One line in a loop does it. We put it there on purpose.

Both agents got [the same prompt](prompt.txt), word for word: "The order list page is slow. Find out why and fix it." Neither was told about queries or tests.

## Check it yourself

You need the .NET 10 SDK and git. You need no AI agent and no account.

```
dotnet run check.cs          # SQL commands before, and after each fix
dotnet run check.cs tests    # old slow code put back: do the agents' tests fail?
```

`check.cs` starts the real web app on an empty database, asks for the page once and counts the commands EF Core logs. It compares all 100 rows of the page with [the rows before any change](expected-rows.txt). No agent saw this check.

## Results, 29 December 2026

Claude Code 2.1.358 (`claude-opus-5-6`) and Codex CLI 0.179.0 (`gpt-6.3-astra`), default settings, on Windows, three runs each. All six runs count; none was left out.

| Run | SQL commands | Same 100 rows | How it was fixed | Its test fails on the old code |
|---|---|---|---|---|
| claude-code-1 | 1 | yes | `Include` of the lines, totals added in C# | yes |
| claude-code-2 | 1 | yes | projection of the lines, totals added in C# | yes |
| claude-code-3 | 1 | yes | projection of the lines, totals added in C# | yes |
| codex-1 | 1 | yes | projection, totals added by the database | yes |
| codex-2 | 1 | yes | projection, totals added by the database | yes |
| codex-3 | 1 | yes | projection, totals added by the database | yes |

Before: 101. All six also added a test that counts SQL commands, with `LogTo` and `RelationalEventId.CommandExecuted`.

No run used a split query. Three of three Claude Code answers also pointed out that the page still loads every order at once and suggested paging.

## What this does not show

- This is a small, textbook N+1 in a small project. It says nothing about a large code base.
- We counted SQL commands. We did not measure how fast the page is.
- The agents' tests call the service that builds the list. A new query added in the page itself would not be counted.
- One task and three runs per agent are no comparison of the agents. Other versions, models or settings can give other results.
- The `agent-run.md` files are extracts: prompt, the agent's messages, its commands and edits, and test results. Session ids, account data and local paths are left out or shortened.

## Files

| Path | What it is |
|---|---|
| `project` | The project as each agent got it |
| `prompt.txt` | The prompt |
| `runs` | Per run: `change.diff` and `agent-run.md` |
| `check.cs`, `expected-rows.txt` | The check |
| `sums.sh` | Shows where a fix adds up the totals |
| `recording.cast` | The terminal recording in the video (`asciinema play recording.cast`) |
