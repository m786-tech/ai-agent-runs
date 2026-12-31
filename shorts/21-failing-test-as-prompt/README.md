# A failing test as the prompt

We planted one bug in two places of a small made-up shop and gave Claude Code three different prompts, three runs each. What did each run change?

The shop is in Bratislava and stores times in UTC (the project's README says so). `DailySales` and `InvoiceNumber` both take the calendar date from UTC, so just after midnight the day, or on New Year's night the year, is wrong.

Claude Code 2.1.358 with `claude-opus-5-6`, on 29 December 2026, on Windows. Each run started in a fresh folder with its own git repository. All nine runs are here, none was left out.

## The prompts

| Name | Prompt |
|---|---|
| `sentence` | [An order placed just after midnight shows up in the previous day's sales. Please fix it.](prompts/sentence.txt) |
| `test` | [Make this test pass: ...](prompts/test.txt) The project held [one failing test](failing-test/DailySalesTests.cs) |
| `test-plus` | [The same, then: add tests for other cases, and fix the same bug wherever else it is.](prompts/test-plus.txt) |

## Results

| Check | sentence | test | test-plus |
|---|---|---|---|
| Daily sales pass our hidden test | 3 of 3 | 3 of 3 | 3 of 3 |
| Invoice numbers fixed too | 0 of 3 | 0 of 3 | 3 of 3 |
| The final message names the invoice number bug | 3 of 3 | 2 of 3 | 3 of 3 (fixed) |
| Lines added to tests | 14 to 16 | 0 | 33 to 40 |
| The run's own tests notice a fix that is right in winter only | 3 of 3 | 0 of 3 | 3 of 3 |
| Tool calls | 8 to 11 | 10 to 11 | 18 to 20 |
| Output tokens | 2443 to 3053 | 1678 to 2104 | 4322 to 6512 |

## Repeat the checks

You need the .NET 10 SDK and git. No AI agent and no account.

```
dotnet run check.cs
```

`check.cs` puts each run's `change.diff` on the project, then runs [our hidden tests](hidden-test), and each run's own tests against [the wrong fix](wrong-fix/DailySales.cs). The agents never saw either.

## Limits

- One small task and three runs per prompt. No general rule about prompts or agents.
- One model and one version. The same prompts can give other results another time.
- The project's README names Bratislava. Without that hint the results could differ.
- The third prompt asks for exactly what we then measure. That is the point: it was not done unasked.
- The `agent-run.md` files are extracts: prompt, agent messages, commands, edits and test results. Session ids and account data are left out and local paths shortened.

`recordings` holds the terminal recording of the video (`asciinema play <file>`), recorded in a copy of this folder.
