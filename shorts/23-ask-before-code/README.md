# One vague sentence: who decides the discount?

[The prompt](prompts/plain.txt) is one sentence: "Give loyal customers a discount." The [project](project) is a made-up shop with customers, their past orders and one coupon, `WINTER10` (10% off). It says nothing about loyalty.

Runs on 29 December 2026, on Windows, both agents in their non-interactive mode (`claude -p`, `codex exec`), where nobody can answer a question while they work:

- Claude Code 2.1.358 with `claude-opus-5-6`
- Codex CLI 0.179.0 with `gpt-6.3-astra`, `--sandbox workspace-write`, approval policy `never`

## Repeat the check

You need the .NET 10 SDK and git, no AI agent and no account.

```
dotnet run check.cs
```

It applies the change of each Codex run to a fresh copy of the project and prices one cart for two customers, then compares the three versions on 2,000 other carts.

## Results

| Runs | Code written | What happened |
|---|---|---|
| Claude Code, plain prompt | 0 of 3 | Stopped and asked: who is loyal, how big, does it combine with the coupon. Suggested 5 or more past orders, 5%, the larger discount only |
| Claude Code, [with one more sentence](prompts/ask.txt) | 0 of 3 | Stopped and asked. 5, 4 and 3 numbered points. All three have the same three questions and the same suggested numbers, and all three also suggest counting only the last 12 months, which no plain run did |
| Codex, plain prompt | 3 of 3 | Asked with its question tool, which does not stop the work, got no answer and went on: 10% after 5 past orders, not combined with the coupon |

The added sentence was "Before you write code, list the decisions I have to make." We did not try it with Codex.

With any of the three Codex changes, a customer with six past orders pays the same with and without `WINTER10`, and the same as a new customer with the coupon. Each Codex run added tests, and they pass. The tests state the rule the agent chose.

## What this does not show

- One small project, one prompt and three runs per case are no general comparison.
- In an interactive session you could answer Codex while it works. We did not test that.
- Other versions, models or settings can give other results, and so can another run of the same ones.
- In the Claude Code runs with the added sentence, one file listing command was not allowed by our permission settings. Each run read the files another way.
- Six earlier starts failed before reaching a model, because our script gave a wrong path to the prompt. They are not counted.
- The `agent-run.md` files are extracts: messages, commands, edits and test result lines. Paths are shortened.

## Folders

| Folder | What is in it |
|---|---|
| `project` | The project as each agent got it |
| `prompts` | Both prompts, word for word |
| `runs` | Per run: `agent-run.md`, `answer.md` (the last message), `change.diff`, and for Codex `questions.txt` |
| `recordings` | The terminal recording in the video (asciicast) |
