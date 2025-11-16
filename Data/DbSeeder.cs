using ASP_OnlineShop.Models;


namespace ASP_OnlineShop.Data
{
    public static class DbSeeder
    {
        public static void Seed(AppDbContext db)
        {
            if (db.Products.Any()) return;


            db.Products.AddRange(
            new Product { Name = "Lenovo IdeaPad 3", Description = "15.6\" FHD, Ryzen 5, 16GB/512GB", Price = 19999, StockQuantity = 8, Category = "Ноутбуки" },
            new Product { Name = "MacBook Air 13 M2", Description = "8GB/256GB", Price = 39999, StockQuantity = 5, Category = "Ноутбуки" },
            new Product { Name = "iPad 10.2", Description = "Wi‑Fi 64GB", Price = 14999, StockQuantity = 12, Category = "Планшети" },
            new Product { Name = "Samsung Galaxy Tab S9", Description = "AMOLED 11\"", Price = 28999, StockQuantity = 6, Category = "Планшети" },
            new Product { Name = "iPhone 15", Description = "128GB", Price = 41999, StockQuantity = 10, Category = "Смартфони" },
            new Product { Name = "Xiaomi Redmi 15", Description = "6/128GB", Price = 8999, StockQuantity = 20, Category = "Смартфони" }
            );


            db.SaveChanges();
        }
    }
}