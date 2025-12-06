using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using OrderApplication.Models;
using OrderApplication.ViewModel;

namespace OrderApplication.Controllers
{
    public class AccountController : Controller
    {
        private UserManager<AppUser> _userManager;
        private SignInManager<AppUser> _signInManager;
        private RoleManager<AppRole> _roleManager;
        public AccountController(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager, RoleManager<AppRole> roleManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByEmailAsync(model.Email);
                if (user != null)

                {
                    await _signInManager.SignOutAsync();//kullanıcın açık olan oturumu kapat
                    var result = await _signInManager.PasswordSignInAsync(user, model.Password, model.RememberMe, true);
                    if (result.Succeeded)
                    {
                        await _userManager.ResetAccessFailedCountAsync(user); //Hatalı giriş sayacı sıfırlanır
                        await _userManager.SetLockoutEndDateAsync(user, null);//Bitiş süresini sıfırlama işlemi kilitlenme işlemi 
                        return RedirectToAction("Index", "Home");
                    }
                    else if (result.IsLockedOut) //Giriş başarısızsa hesap kilitlenmişse bu
                    {
                        var lockoutDate = await _userManager.GetLockoutEndDateAsync(user);
                        var timeleft = lockoutDate.Value - DateTime.UtcNow;
                        ModelState.AddModelError("", $"Hesabınız kilitledi, Lütfen {timeleft.Minutes} dakika sonra deneyiniz.");
                    }
                 
                    else//Yanlış şifre girilmişse parola hatalı der.
                    {
                        ModelState.AddModelError("", "parolanız hatalı");
                    }
                }

                else
                {
                    ModelState.AddModelError("", "User not found.");
                }
            }
            return View(model);
        }
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login");
        }

        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = new AppUser
                {
                    UserName = model.UserName,
                    Email = model.Email
                };
                var result = await _userManager.CreateAsync(user, model.Password);
                if (result.Succeeded)
                {
                    await _userManager.AddToRoleAsync(user, "Kullanıcı Standart");
                    //Email onayı işlemleri burada yapılabilir.
                    return RedirectToAction("Login", "Account");
                }
                else
                {
                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError("", error.Description);
                    }
                }
            }
            return View(model);



        }
    }
}
