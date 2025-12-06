using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OrderApplication.Models
{
    public class Product
    {
       [Key]
        public int  Id{ get; set; }
        [Required]
        public string? Name { get; set; }
        [Required]
        
        public decimal? Price { get; set; }
        
        [Display(Name = "İçerik Resim")]
        public string? Image { get; set; }

        [NotMapped]
        public IFormFile? ImageFile { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public string? UserId { get; set; }

        public AppUser? User { get; set; }


    }
}
