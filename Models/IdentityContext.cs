using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace OrderApplication.Models
{
    public class IdentityContext : IdentityDbContext<AppUser, AppRole, string>
    {
        public IdentityContext(DbContextOptions<IdentityContext> options) : base(options)
        {
        }

        // Eğer AppUser ve AppRole dışında tablolar varsa buraya DbSet eklenir
        public DbSet<Product> Products { get; set; }

        public DbSet<SepetItem> SepetItems { get; set; }

        public DbSet<Order> Orders { get; set; }

        public DbSet<OrderBook> OrderBooks { get; set; }
    }
}
