using System.ComponentModel.DataAnnotations;

namespace OrderApplication.Models
{
    public class Order
    {
        [Key]   
        public int Id { get; set; }
        public string? UserId { get; set; }
        public AppUser User { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.Now;
        
        public string OrderStatus { get; set; }

        public decimal? TotalAmount { get; set; }

        public List<OrderBook> OrderBooks { get; set; } = new List<OrderBook>();
    }
}
