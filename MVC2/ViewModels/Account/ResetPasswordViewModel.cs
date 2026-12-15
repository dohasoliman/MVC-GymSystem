using System.ComponentModel.DataAnnotations;

namespace MVC2.ViewModels.Account
{
    public class ResetPasswordViewModel
    {
        public string Email { get; set; }
        public string Token { get; set; }

        [Required(ErrorMessage = "New Password is required")]
        [Display(Name ="New Password")]
        [DataType(DataType.Password)]
        public string NewPassword { get; set; }


        [Required(ErrorMessage = "Confirm New Password")]
        [DataType(DataType.Password)]
        [Display(Name = " Confirm Password")]
        [Compare("NewPassword", ErrorMessage = "passwords dont match")]
        public string ConfirmPassword { get; set; }
    }
}
