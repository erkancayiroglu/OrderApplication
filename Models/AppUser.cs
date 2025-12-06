using Microsoft.AspNetCore.Identity;

namespace OrderApplication.Models
{
    public class AppUser:IdentityUser
    {
        List<Order> Orders { get; set; } = new List<Order>();
    }
}
