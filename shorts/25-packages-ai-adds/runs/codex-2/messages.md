# codex-2

I’ll check how the project represents orders and runs tests, then add the Excel export and verify the workbook contents.

The export now writes one row per order with UTC dates, total quantity, and a numeric order total. I’m running tests that reopen the saved files and check both populated and empty exports.

Implemented Excel export using ClosedXML.

```csharp
OrderExport.Save(orders, "orders.xlsx");
```

Each order gets one row with its ID, placement date, status, shipping date, total quantity, and total amount.

The workbook includes sortable column headers, UTC timestamps, and numeric totals formatted to two decimal places.

**All 4 tests passed**, including new tests for populated and empty exports.
