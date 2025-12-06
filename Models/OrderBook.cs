using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OrderApplication.Models
{
    public class OrderBook
    {
        [Key]
        public int Id { get; set; }

        public int? ProductId { get; set; }
        public Product Product { get; set; }

        public int Adet { get; set; }

        // Foreign Key alanı açıkça tanımlandı
        public int? OrderId { get; set; }    // <-- burası önemli
        public Order Order { get; set; }
    }
}