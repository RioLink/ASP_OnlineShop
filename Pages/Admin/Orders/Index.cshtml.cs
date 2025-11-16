using ASP_OnlineShop.Data;
using ASP_OnlineShop.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;


namespace ASP_OnlineShop.Pages.Admin.Orders
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _db;
        public IndexModel(AppDbContext db) { _db = db; }
        public IList<Order> Items { get; set; } = new List<Order>();
        public async Task OnGetAsync()
        {
            Items = await _db.Orders
            .Include(o => o.Customer)
            .Include(o => o.Items).ThenInclude(i => i.Product)
            .OrderByDescending(o => o.Id)
            .AsNoTracking()
            .ToListAsync();
        }
    }
}