namespace Shop.Web.Data;

/// <summary>The same invented data on every computer.</summary>
public static class Seed
{
    public static void Run(ShopDb db)
    {
        if (db.Orders.Any()) return;

        string[] names = ["Anna", "Boris", "Clara", "David", "Eva", "Filip", "Gita", "Hugo", "Iris", "Jakub"];
        string[] products = ["Mug", "Pen", "Notebook", "Poster", "Sticker", "Bag", "Cap"];
        var customers = names.Select(name => new Customer { Name = name }).ToList();

        for (var i = 1; i <= 100; i++)
        {
            var order = new Order
            {
                Customer = customers[i % customers.Count],
                PlacedAt = new DateTime(2026, 11, 1, 8, 0, 0).AddHours(i * 7),
            };
            // every tenth order is still empty
            for (var j = 0; j < (i % 10 == 0 ? 0 : 1 + i % 4); j++)
            {
                order.Lines.Add(new OrderLine
                {
                    Product = products[(i + j) % products.Length],
                    Quantity = 1 + (i + j) % 3,
                    UnitPrice = 1.15m + (i * 3 + j) % 20,
                });
            }
            db.Orders.Add(order);
        }
        db.SaveChanges();
    }
}
