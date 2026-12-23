using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.ViewModels.AccountViewModels
{
    public class LoginViewModel
    {
        [EmailAddress(ErrorMessage ="Must be vaild Email")]
        [Required(ErrorMessage ="Email is Required")]
        public string Email { get; set; } = default!;

        [DataType(DataType.Password)]
        [Required(ErrorMessage = "Password is Required")]
        public string Password { get; set; } = default!;

        [Display(Name ="Rember Me")]
        public bool RememberMe { get; set; } 
    }
}
