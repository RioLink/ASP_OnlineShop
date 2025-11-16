using ASP_OnlineShop.Data;
using ASP_OnlineShop.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;


namespace ASP_OnlineShop.Pages.Admin.Products
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _db;
        public IndexModel(AppDbContext db) { _db = db; }
        public IList<Product> Items { get; set; } = new List<Product>();
        public async Task OnGetAsync() => Items = await _db.Products.AsNoTracking().ToListAsync();
    }
}