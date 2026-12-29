# codex-3

I’ll check how the project represents orders and handles exports, then add the Excel export and test it.

The export writes one row per order with UTC timestamps, item counts, and numeric totals. I’m running tests that reopen the workbook and check the saved values, including an empty order list.

Added Excel export using ClosedXML, with one row per order containing the order ID, placement date, status, shipping date, item count, and total.

Dates use UTC, and totals are numeric so the accountant can use Excel formulas.

```csharp
using var file = File.Create("orders.xlsx");
OrderExport.WriteXlsx(orders, file);
```

Added tests for empty exports, order sequence, totals, dates, and shipping status.

**All 4 tests passed**, including both new export tests.
