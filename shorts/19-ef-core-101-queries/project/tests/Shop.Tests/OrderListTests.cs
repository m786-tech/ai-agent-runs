using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Shop.Web.Data;
using Shop.Web.Orders;

namespace Shop.Tests;

public class OrderListTests
{
    [Fact]
    public async Task ListsAllOrdersNewestFirst()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        await using var db = new ShopDb(new DbContextOptionsBuilder<ShopDb>().UseSqlite(connection).Options);
        await db.Database.EnsureCreatedAsync();
        Seed.Run(db);

        var rows = await new OrderListService(db).GetAsync();

        Assert.Equal(100, rows.Count);
        Assert.Equal(100, rows[0].Number);
    }
}
