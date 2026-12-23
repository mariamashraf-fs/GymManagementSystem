using GymManagementSystem.Entities.Enums;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.ViewModels.MemberViewModels
{
    public class CreateMemberViewModel
    {
        [Required(ErrorMessage = "Name is required")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 50 characters")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Name can only contain letters and spaces")]
        public string Name { get; set; } = default!;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [StringLength(100, ErrorMessage = "Email at max is 100 characters")]
        public string Email { get; set; } = default!;

        [Required(ErrorMessage = "Phone is required")]
        [DataType(DataType.PhoneNumber)]
        [RegularExpression(@"^(010|011|012|015)\d{8}$", ErrorMessage = "Phone number must be 10 digits")]
        public string Phone { get; set; } = default!;

        [Required(ErrorMessage = "Gender is required")]
        [EnumDataType(typeof(Gender))]
        public Gender Gender { get; set; } = default!;

        [Display(Name = "Date of Birth")]
        [DataType(DataType.Date)]
        [Required(ErrorMessage = "Date of Birth is required")]
        public DateOnly DateOfBirth { get; set; } = default!;


        [Required(ErrorMessage = "Building Number is required")]
        [Range(1, 9999, ErrorMessage = "Building Number must be between 1 and 9999")]
        [Display(Name = "Building Number")]
        public int BuildingNumber { get; set; }



        [Required(ErrorMessage = "Street is required")]
        [StringLength(100, ErrorMessage = "Street at max is 100 characters")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Street can only contain letters and spaces")]
        public string Street { get; set; } = default!;


        [Required(ErrorMessage = "City is required")]
        [StringLength(100, ErrorMessage = "City at max is 100 characters")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "City can only contain letters and spaces")]
        public string City { get; set; } = default!;

        [Display(Name = "Photo")]
        public IFormFile? PhotoFile { get; set; }

    }
}