using System.ComponentModel.DataAnnotations;

namespace OrderApplication.Models
{
    public class SepetItem
    {
        [Key]
        public int Id { get; set; }
        public int? ProductId { get; set; }

        public Product Product { get; set; }
        public string? UserId { get; set; }
        public AppUser User { get; set; }

        public int Adet { get; set; }
    }
}
