# What one AI bug fix costs

Three Claude models in Claude Code, the same planted C# bug, the same [prompt](prompt.txt), three runs each. Claude Code 2.1.358 on Windows, 29 December 2026, default settings. The project, "Example Shop", is made up.

| Model | Fix passes the hidden test | Cost per run, USD | Three runs, USD | Tokens sent / written, three runs |
|---|---|---|---|---|
| `claude-opus-5-6` | 3 of 3 | 0.198 to 0.265 | 0.664 | 490,808 / 10,440 |
| `claude-sonnet-5-6` | 3 of 3 | 0.114 to 0.128 | 0.367 | 687,080 / 10,952 |
| `claude-haiku-5-5` | 3 of 3 | 0.0054 to 0.0112 | 0.025 | 740,336 / 15,756 |

The amounts are `total_cost_usd` from the last record of each run: Claude Code's own estimate from token counts at API list prices. It is [not a bill](https://code.claude.com/docs/en/costs), and on Pro and Max plans usage is billed differently. "Tokens sent" is input, cache writes and cache reads of all calls together, so the same text is counted each time it is sent again.

## Repeat the checks

You need the .NET 10 SDK and git, no AI agent and no account.

```
dotnet run check.cs total       the three runs of each model added up
dotnet run check.cs cost        each run
dotnet run check.cs hidden      our hidden test on all nine fixes, and on the old code, where it fails
dotnet run check.cs price       the reported cost recomputed from tokens and list prices
dotnet run check.cs own-tests   each run's own tests on the old code, where they fail
```

The runs themselves were started like this, each in a fresh copy of `project` with its own git repository:

```
claude -p "<prompt.txt>" --model <model> --setting-sources project --strict-mcp-config \
  --permission-mode acceptEdits --allowedTools "Bash(dotnet:*)" "PowerShell(dotnet:*)" \
  --output-format stream-json --verbose
```

To measure your own task, run it with `--output-format json` and read `total_cost_usd`.

## What this does not show

- One small task and three runs per model are no verdict on the models. On other tasks the fixes and the amounts can differ.
- The hidden test checks the amounts. It does not grade the code, the tests or the explanation.
- In these runs Claude Code wrote the prompt cache for 1 hour, which has a higher write price than the 5 minute cache. With other cache settings the amounts differ.
- Runs followed each other, so a run could read a part of the prompt that an earlier run had cached.
- `claude-haiku-5-5` has a higher price for prompts over 100,000 tokens. These prompts were far below that.
- No run used a second model: `modelUsage` in each result lists only the model asked for.
- Some runs tried commands that our settings did not allow. Those did not run, and the `agent-run.md` files mark them.

## Files

`results` holds the usage numbers of each run, `runs` the `change.diff` and `agent-run.md` of each run, `price.cast` the terminal recording in the video. The `agent-run.md` files are extracts with local paths shortened.
