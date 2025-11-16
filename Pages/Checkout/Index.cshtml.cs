using ASP_OnlineShop.Data;
using ASP_OnlineShop.Models;
using ASP_OnlineShop.Services;
using ASP_OnlineShop.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;


namespace ASP_OnlineShop.Pages.Checkout
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _db;
        private readonly ICartService _cart;
        public IndexModel(AppDbContext db, ICartService cart) { _db = db; _cart = cart; }


        [BindProperty] public Customer Customer { get; set; } = new();
        public CartVm Cart { get; set; } = new();
        public decimal Total => _cart.Sum();


        public void OnGet()
        {
            Cart = _cart.Get();
        }


        public async Task<IActionResult> OnPostAsync()
        {
            Cart = _cart.Get();
            if (!ModelState.IsValid || !Cart.Items.Any())
            {
                return Page();
            }


            // Зберегти/знайти покупця (по Email)
            var existing = await _db.Customers.FirstOrDefaultAsync(c => c.Email == Customer.Email);
            if (existing == null)
            {
                _db.Customers.Add(Customer);
            }
            else
            {
                existing.FirstName = Customer.FirstName;
                existing.LastName = Customer.LastName;
                Customer = existing;
            }
            await _db.SaveChangesAsync();


            var order = new Order
            {
                CustomerId = Customer.Id,
                OrderDate = DateTime.UtcNow,
                TotalAmount = Total
            };
            foreach (var i in Cart.Items)
            {
                order.Items.Add(new OrderItem
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    Price = i.Price
                });


                var prod = await _db.Products.FindAsync(i.ProductId);
                if (prod != null)
                {
                    prod.StockQuantity = Math.Max(0, prod.StockQuantity - i.Quantity);
                }
            }


            _db.Orders.Add(order);
            await _db.SaveChangesAsync();


            _cart.Clear();
            TempData["Msg"] = $"Замовлення #{order.Id} оформлено";
            return RedirectToPage("/Products/Index");
        }
    }
}