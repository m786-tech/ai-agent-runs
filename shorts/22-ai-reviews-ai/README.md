# 22. Three hidden bugs, six AI reviews

One invented commit in a made-up shop: item returns with refunds (.NET 10). We put three bugs into it.
Claude Code 2.1.358 (`claude-opus-5-6`) and Codex CLI 0.179.0 (`gpt-6.3-astra`) reviewed it, read only,
three times each, on 29 December 2026, with the [same prompt](prompt.txt).

| Reported | Claude Code | Codex |
|---|---|---|
| Return accepted almost a day after the 14 days | 3 of 3 | 3 of 3 |
| Another customer can read the returns | 3 of 3 | 3 of 3 |
| A cancelled request can be refunded twice | 3 of 3 | 3 of 3 |
| Not planted: the lock makes all returns wait for one payment | 2 of 3 | 3 of 3 |
| False alarms | 0 | 0 |

[The scoring rules](criteria.md) were written before the runs. The reviews were scored by reading them;
`bash score.sh` is only a word search that gives the same counts.

## Check it without an AI agent

You need the .NET 10 SDK.

```
dotnet run check.cs
```

The commit's own 5 tests pass. Our 3 hidden tests fail on the commit and pass with `fixed/ReturnService.cs`.
The slow payment test fails on the commit (the fixed file does not change the lock).

## What this does not show

- One small commit and three runs per agent say nothing general about either tool, or about large changes.
- The rule for the return period stands in a code comment, and the missing owner check leaves a parameter unused.
  Both make those bugs easier to see.
- No review ran the tests. The agents could only read.
- We first ran six other reviews. Our sample still held a test hook that pointed at the third bug, so we removed
  it and ran all six again. The [excluded reviews](excluded) also found all three.

## Files

`project` the code after the commit, `change.diff` the commit, `runs` the six reviews word for word with their
commands (local paths shortened), `hidden-test`, `fixed`, `recordings` the terminal recording of the video.
