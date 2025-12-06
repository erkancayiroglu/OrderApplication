using System.ComponentModel.DataAnnotations;

namespace OrderApplication.ViewModel
{
    public class CreateViewModel
    {
        public string UserName { get; set; } = null!;
        [EmailAddress(ErrorMessage = "Invalid email address.")]
        public string Email { get; set; } = null!;
        [DataType(DataType.Password)]
        public string Password { get; set; } = null!;
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Parolalar eşleşmiyor.")]
        public string ConfirmPassword { get; set; } = null!;


    }
}
