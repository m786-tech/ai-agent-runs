# Claude Code with the tool

## Prompt

```text
Why has order 1042 not been shipped yet?
```

**ToolSearch** `select:mcp__shop__find_order`

**Tool** `mcp__shop__find_order` with `{"number": 1042}`

Result:

```json
{"Number":1042,"Status":"Paid","WaitsFor":"Blue mug, back in stock on 14 January","Total":39.60}
```

## Agent

Order 1042 hasn't shipped because it's waiting for a **blue mug that is out of stock**. The mug is expected back in stock on **14 January**.

The order is paid (total 39.60), so the stock is the only thing the record shows holding it up. It doesn't give a shipping date, or say whether any other items could be sent ahead separately.
