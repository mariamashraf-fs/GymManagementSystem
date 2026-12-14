using GymManagementSystem.Entities.Enums;
using GymManagementSystem.ViewModels.GymUserViewModels;
using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.ViewModels.TrainerViewModels
{
    public class CreateTrainerViewModel: CreateGymUserViewModel
    {
        [Required(ErrorMessage ="Speciality is Required")]
        [EnumDataType(typeof(Specialities))]
        public Specialities Speciality { get; set; }
    }
}
