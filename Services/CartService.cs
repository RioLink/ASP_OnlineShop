using ASP_OnlineShop.Data;
using ASP_OnlineShop.Utils;
using ASP_OnlineShop.ViewModels;

namespace ASP_OnlineShop.Services
{
    public class CartService : ICartService
    {
        private readonly AppDbContext _db;
        private readonly IHttpContextAccessor _http;
        private const string KEY = "CART";

        public CartService(AppDbContext db, IHttpContextAccessor httpAccessor)
        {
            _db = db;
            _http = httpAccessor;
        }

        private CartVm Current
        {
            get
            {
                var cart = _http.HttpContext!.Session.GetObject<CartVm>(KEY);
                if (cart == null)
                {
                    cart = new CartVm();
                    _http.HttpContext!.Session.SetObject(KEY, cart);
                }
                return cart;
            }
        }

        public CartVm Get() => Current;

        public void Add(int productId, int quantity = 1)
        {
            var prod = _db.Products.Find(productId);
            if (prod == null) return;

            var existing = Current.Items.FirstOrDefault(i => i.ProductId == productId);

            if (existing == null)
            {
                Current.Items.Add(new CartItemVm
                {
                    ProductId = productId,
                    Name = prod.Name,
                    Price = prod.Price,
                    Quantity = Math.Max(1, quantity)
                });
            }
            else
            {
                existing.Quantity += Math.Max(1, quantity);
            }

            Save();
        }

        public void Update(int productId, int quantity)
        {
            var it = Current.Items.FirstOrDefault(i => i.ProductId == productId);
            if (it == null) return;

            it.Quantity = Math.Max(0, quantity);

            if (it.Quantity == 0)
                Current.Items.Remove(it);

            Save();
        }

        public void Remove(int productId)
        {
            Current.Items.RemoveAll(i => i.ProductId == productId);
            Save();
        }

        public void Clear()
        {
            Current.Items.Clear();
            Save();
        }

        public decimal Sum() => Current.Items.Sum(i => i.Price * i.Quantity);

        private void Save() =>
            _http.HttpContext!.Session.SetObject(KEY, Current);
    }
}
