using ASP_OnlineShop.Data;
using ASP_OnlineShop.Models;
using ASP_OnlineShop.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;


namespace ASP_OnlineShop.Pages.Products
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _db;
        private readonly ICartService _cart;
        public IndexModel(AppDbContext db, ICartService cart)
        {
            _db = db; _cart = cart;
        }


        public IList<Product> Items { get; set; } = new List<Product>();
        [BindProperty(SupportsGet = true)] public string? Category { get; set; }
        [BindProperty(SupportsGet = true)] public string? Sort { get; set; } // price_asc | price_desc


        public async Task OnGetAsync()
        {
            var q = _db.Products.AsQueryable();
            if (!string.IsNullOrWhiteSpace(Category))
                q = q.Where(p => p.Category == Category);


            q = Sort switch
            {
                "price_desc" => q.OrderByDescending(p => p.Price),
                "price_asc" => q.OrderBy(p => p.Price),
                _ => q.OrderBy(p => p.Name)
            };


            Items = await q.AsNoTracking().ToListAsync();
        }


        public IActionResult OnPostAddToCart(int id)
        {
            _cart.Add(id, 1);
            TempData["Msg"] = "Товар додано до кошика";
            return RedirectToPage();
        }
    }
}