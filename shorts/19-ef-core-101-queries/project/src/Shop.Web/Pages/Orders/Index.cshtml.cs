using Microsoft.AspNetCore.Mvc.RazorPages;
using Shop.Web.Orders;

namespace Shop.Web.Pages.Orders;

public class IndexModel(OrderListService orders) : PageModel
{
    public IReadOnlyList<OrderRow> Rows { get; private set; } = [];

    public async Task OnGetAsync() => Rows = await orders.GetAsync();
}
