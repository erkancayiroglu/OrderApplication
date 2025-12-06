using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OrderApplication.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

var connectionString = builder.Configuration.GetConnectionString("database");
builder.Services.AddDbContext<IdentityContext>(options =>
    options.UseSqlServer(connectionString));


builder.Services.AddIdentity<AppUser, AppRole>()
    .AddEntityFrameworkStores<IdentityContext>();// Kimlik verileri veritabanýnda tutulacak.
   
builder.Services.Configure<IdentityOptions>(options =>
{
    options.Password.RequiredLength = 6; //Karakter Uzunluk
    options.Password.RequireNonAlphanumeric = false;// numric deðer istiyor muyuz.
    options.Password.RequireLowercase = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireDigit = false;//sadece sayýsal deðerler olailir

   
    options.User.AllowedUserNameCharacters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+";

    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    options.Lockout.MaxFailedAccessAttempts = 5;

  
});

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";//Giriþ yapmak istediðmizde artýk bura
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.SlidingExpiration = true; //kullanaýcý giriþ yaptýðýnda her defasýnda 30 olur.
    options.ExpireTimeSpan = TimeSpan.FromDays(30);//Giriþ yapýldýktan sonra 30 gün süre var 

});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();//Giriþ için önemli



app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
IdentitySeedData.IdentityTestUser(app);
app.Run();
