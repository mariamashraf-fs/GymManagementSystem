using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.ViewModels.SessionViewModels
{
    public class CreateSessionViewModel
    {
        [Required(ErrorMessage = "Description is required")]
        [StringLength(500, MinimumLength = 5, ErrorMessage = "Description must be between 5 and 500 characters")]
        public string Description { get; set; } = default!;

        [Required(ErrorMessage = "Capacity is required")]
        [Range(1, 25, ErrorMessage = "Capacity must be between 1 and 25")]
        public int Capacity { get; set; } = 15;

        [Required(ErrorMessage = "Start Date & Time is required")]
        [Display(Name = "Start Date & Time")]
        public DateTime StartDate { get; set; } = DateTime.Now.Date.AddDays(1).AddHours(10);

        [Required(ErrorMessage = "End Date & Time is required")]
        [Display(Name = "End Date & Time")]
        public DateTime EndDate { get; set; } = DateTime.Now.Date.AddDays(1).AddHours(11);

        [Required(ErrorMessage = "Trainer is required")]
        [Display(Name = "Trainer")]
        public int TrainerId { get; set; }

        public IEnumerable<SelectListItem> Trainers { get; set; } = [];
    }
}