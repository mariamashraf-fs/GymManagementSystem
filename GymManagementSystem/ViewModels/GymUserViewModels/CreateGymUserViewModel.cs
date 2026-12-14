using GymManagementSystem.Entities.Enums;
using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.ViewModels.GymUserViewModels
{
    public class CreateGymUserViewModel
    {
        [Required(ErrorMessage = "Name is Required")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 50")]
        // Regex Name Pattern @: Format , starts with ^ , [a-zA-Z\s]:Required Format, +:more than one ends with $
        [RegularExpression(@"^[a-zA-Z\s$]+", ErrorMessage = "Name must be letters or spaces only ")]
        public string Name { get; set; } = default!;

        [Required(ErrorMessage = "Email is Required")]
        [StringLength(100, ErrorMessage = "Email at max is 100 chars")]
        // Check email format
        [EmailAddress(ErrorMessage = "Wrong Email Format")]
        public string Email { get; set; } = default!;

        [Required(ErrorMessage = "Phone is Required")]
        //Tele Input
        [DataType(DataType.PhoneNumber)]
        [RegularExpression(@"^(010|011|012|015)\d{8}$", ErrorMessage = "Phone must be Egyptian number")]
        public string Phone { get; set; } = default!;

        [Required(ErrorMessage = "Date of Birth is Required")]
        // Date Input
        [DataType(DataType.Date)]
        [Display(Name = "Date of Birth")]
        public DateOnly DOB { get; set; }

        [Required(ErrorMessage = "Gender is Required")]
        // Prevent using any number EXCEPT used in Enum
        [EnumDataType(typeof(Gender))]
        public Gender Gender { get; set; }

        [Required(ErrorMessage = "Building Number is Required")]
        [Range(1, 9000, ErrorMessage = "Building number must be Invalid Range[1-900]")]
        [Display(Name = "Building NO.")]
        public int BuildingNumber { get; set; }

        [Required(ErrorMessage = "City is Required")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "City must be between 2 and 50")]
        // Regex Name Pattern @: Format , starts with ^ , [a-zA-Z\s]:Required , +:more than one
        [RegularExpression(@"^[a-zA-Z\s$]+", ErrorMessage = "City must be letters or spaces only ")]
        public string City { get; set; } = default!;

        [Required(ErrorMessage = "Street is Required")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Street must be between 2 and 50")]
        // Regex Name Pattern @: Format , starts with ^ , [a-zA-Z\s]:Required , +:more than one
        [RegularExpression(@"^[a-zA-Z\s$]+", ErrorMessage = "Street must be letters or spaces only ")]
        public string Street { get; set; } = default!;
    }
}
