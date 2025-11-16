using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace ASP_OnlineShop.Models
{
    public class Order
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public Customer Customer { get; set; } = null!;


        public DateTime OrderDate { get; set; } = DateTime.UtcNow;


        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }


        public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
    }
}