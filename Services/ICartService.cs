using ASP_OnlineShop.ViewModels;


namespace ASP_OnlineShop.Services
{
    public interface ICartService
    {
        CartVm Get();
        void Add(int productId, int quantity = 1);
        void Update(int productId, int quantity);
        void Remove(int productId);
        void Clear();
        decimal Sum();
    }
}