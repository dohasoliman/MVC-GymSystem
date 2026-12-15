using System.ComponentModel.DataAnnotations;

namespace MVC2.ViewModels.Account
{
    public class LoginViewModel
    {
        [Required(ErrorMessage ="email is required")]
        [EmailAddress(ErrorMessage ="Enter a valid email")]
        public string Email { get; set; }


        [Required(ErrorMessage = "password is required")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Display(Name = "Remember Me")]
        public bool RememberMe { get; set; }
    }
}
