using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace OrderApplication.Models
{
    public class IdentitySeedData
    {
        private const string adminUser = "Yonetici";
        private const string adminPassword = "Admin_123";

        public static async Task IdentityTestUser(IApplicationBuilder app)
        {
            var context=app.ApplicationServices.CreateScope().ServiceProvider.GetRequiredService<IdentityContext>();

            if(context.Database.GetAppliedMigrations().Any())
            {   
                context.Database.Migrate();
            }
            var userManager = app.ApplicationServices.CreateScope().ServiceProvider.GetRequiredService<UserManager<AppUser>>();
            var roleManager = app.ApplicationServices.CreateScope().ServiceProvider.GetRequiredService<RoleManager<AppRole>>();
            if(!await roleManager.RoleExistsAsync("Admin"))
            {
                await roleManager.CreateAsync(new AppRole { Name = "Admin" });
            }
            var user = await userManager.FindByNameAsync(adminUser);

            if (user == null) 
            {


                user = new AppUser
                {
                    UserName = adminUser,
                    Email = "admin@example.com",
                    PhoneNumber = "05312663552"
                };

                var results = await userManager.CreateAsync(user, adminPassword);
                if (results.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, "Admin"); //Kullanıcıyı Admin Rolüne Ekleme işlemi yap.
                }
                else
                {
                    // Hata varsa buradan loglayalım
                    foreach (var error in results.Errors)
                    {
                        Console.WriteLine($"Kullanıcı oluşturma hatası: {error.Description}");
                    }
                }

            }


        }
    }
}
