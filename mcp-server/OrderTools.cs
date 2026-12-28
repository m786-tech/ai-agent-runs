using System.ComponentModel;
using System.Text.Json;
using ModelContextProtocol.Server;

[McpServerToolType]
public static class OrderTools
{
    [McpServerTool(ReadOnly = true), Description("Finds an order of the shop by its number.")]
    public static string FindOrder([Description("The order number, for example 1042")] int number)
    {
        var file = Path.Combine(AppContext.BaseDirectory, "orders.json");
        var orders = JsonSerializer.Deserialize<List<Order>>(File.ReadAllText(file))!;
        var order = orders.Find(o => o.Number == number);
        return order is null ? $"There is no order {number}." : JsonSerializer.Serialize(order);
    }
}

public sealed record Order(int Number, string Status, string WaitsFor, decimal Total);
