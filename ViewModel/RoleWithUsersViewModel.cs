using OrderApplication.Models;

namespace OrderApplication.ViewModel
{
    public class RoleWithUsersViewModel
    {
        public AppRole Role { get; set; }

        public List<AppUser> Users { get; set; }
    }
}
