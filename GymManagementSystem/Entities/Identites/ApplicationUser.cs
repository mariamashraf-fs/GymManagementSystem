using Microsoft.AspNetCore.Identity;

namespace GymManagementSystem.Entities.Identites
{
    public class ApplicationUser:IdentityUser
    {
        public string FName { get; set; } = default!;
        public string LName { get; set; } = default!;
    }
}
