using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.Entities
{
    public class Plan :BaseEntity
    {
        public string Name { get; set; } = default!;
        //[Required(ErrorMessage = "Description is required")]
        //[Length(5,100,ErrorMessage ="Description must be between 5 and 100 characters")]
        public string Description { get; set; } = default!;
        //[Range(1,365,ErrorMessage ="Duration must be between 1 and 365 days")]
        public int DurationDays { get; set; }
        //[Range(0.1,10000,ErrorMessage ="Price must be between 0.1 and 10000")]
        public decimal Price { get; set; }
        public bool IsActive { get; set; }

        public ICollection<Membership>PlanSubscriptions { get; set; } = default!;
    }
}
