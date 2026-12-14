using GymManagementSystem.Entities.Enums;

namespace GymManagementSystem.ViewModels.TrainerViewModels
{
    public class TrainerDetailsViewModel:TrainerViewModel
    {
        public Gender Gender { get; set; }

        public string DOB { get; set; } = default!;

        public DateTime HiringDate { get; set; } = default!;
    }
}
