using System.ComponentModel.DataAnnotations;


namespace ASP_OnlineShop.Models
{
    public class Product
    {
        public int Id { get; set; }


        [Required, StringLength(200)]
        public string Name { get; set; } = string.Empty;


        [StringLength(4000)]
        public string? Description { get; set; }


        [Range(0, 1_000_000)]
        public decimal Price { get; set; }


        [Range(0, int.MaxValue)]
        public int StockQuantity { get; set; }


        [Required, StringLength(100)]
        public string Category { get; set; } = string.Empty; // Ноутбуки / Планшети / Смартфони
    }
}