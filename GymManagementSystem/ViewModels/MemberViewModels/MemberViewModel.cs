using GymManagementSystem.Entities.Enums;

namespace GymManagementSystem.ViewModels.MemberViewModels
{
    public class MemberViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;

        public string Phone { get; set; } = default!;
        public string Gender { get; set; } = default!;
        public string? Photo { get; set; }
    }
}
