# Claude Code without the tool

## Prompt

```text
Why has order 1042 not been shipped yet?
```

## Agent

I'll check whether there's any order data in this workspace.

**Glob** `**/*`

**Grep** `1042`

**Glob** `*.md`

## Agent

I can't tell you why order 1042 hasn't shipped, because I don't have access to any order data. The working directory is empty, I have no saved notes about the order, and no order, shop or shipping system is connected to this session.

To look into it, I'd need one of these:

- **A connection to your order system:** add its MCP server with `claude mcp add`, or check `/mcp` if you expected one to be connected already. The folder is named `mcp-empty`, so this session may have been started without your usual servers.
- **An export or logs:** put a CSV, JSON or log file in this folder, or give me the path.
- **The order details:** paste the order's status, history or any error messages here.
- **The code or database:** if you run the system yourself, point me to the repo or tell me how to query it (read-only is enough).

If you're checking it yourself in the meantime, the usual causes are:

- payment not captured, or held for fraud review
- an item out of stock or on backorder
- an invalid or incomplete address
- a failed shipping label or carrier booking
- the order never syncing to the warehouse

Which system is the order in?
