using ASP_OnlineShop.Data;
using ASP_OnlineShop.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;


namespace ASP_OnlineShop.Pages.Admin.Products
{
    public class CreateModel : PageModel
    {
        private readonly AppDbContext _db;
        public CreateModel(AppDbContext db) { _db = db; }
        [BindProperty] public Product Item { get; set; } = new();
        public void OnGet() { }
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();
            _db.Products.Add(Item);
            await _db.SaveChangesAsync();
            return RedirectToPage("Index");
        }
    }
}