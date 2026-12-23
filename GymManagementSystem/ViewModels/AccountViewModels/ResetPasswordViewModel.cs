using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.ViewModels.AccountViewModels
{
    public class ResetPasswordViewModel
    {

        [Required(ErrorMessage ="New Password is required")]
        [DataType(DataType.Password)]
        [Display(Name ="New Password")]
        public string NewPassword { get; set; } = default!;
        
        [Required(ErrorMessage = "Confirm Password is required")]
        [DataType(DataType.Password)]
        [Display(Name = "Confirm Password")]
        [Compare(nameof(NewPassword),ErrorMessage ="Passwords not match")]
        public string ConfirmedPassword { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Token { get; set; } = default!;

    }
}
