using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.ViewModels.MembershipViewModels
{
    public class CreateMembershipViewModel
    {
        [Range(1,9000,ErrorMessage ="Member must be between 1 and 9000")]
        [Display(Name ="Member")]
        public int MemberId { get; set; }

        [Display(Name = "Plan")]
        [Range(1, 9000, ErrorMessage = "Plan must be between 1 and 9000")]

        public int PlanId { get; set; }

        [Required(ErrorMessage = "Start Date is required")]
        [Display(Name = "Start Date")]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }
    }
}
