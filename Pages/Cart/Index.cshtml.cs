using ASP_OnlineShop.Services;
using ASP_OnlineShop.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;


namespace ASP_OnlineShop.Pages.Cart
{
    public class IndexModel : PageModel
    {
        private readonly ICartService _cart;
        public IndexModel(ICartService cart) { _cart = cart; }


        public CartVm Cart { get; set; } = new();
        public decimal Total => _cart.Sum();


        public void OnGet()
        {
            Cart = _cart.Get();
        }


        public IActionResult OnPostUpdate(int id, int qty)
        {
            _cart.Update(id, qty);
            return RedirectToPage();
        }


        public IActionResult OnPostRemove(int id)
        {
            _cart.Remove(id);
            return RedirectToPage();
        }


        public IActionResult OnPostClear()
        {
            _cart.Clear();
            return RedirectToPage();
        }
    }
}