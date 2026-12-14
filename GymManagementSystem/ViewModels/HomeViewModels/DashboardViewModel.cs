using GymManagementSystem.ViewModels.SessionViewModels;

namespace GymManagementSystem.ViewModels.HomeViewModels
{
    public class DashboardViewModel
    {
        public int TotalMembers { get; set; }
        public int TotalTrainers { get; set; }
        public int TotalPlans { get; set; }
        public int ActivePlans { get; set; }

        public int ActiveMemberships { get; set; }
        public int UpcomingMemberships { get; set; }
        public int ExpiredMemberships { get; set; }

        public int UpcomingSessions { get; set; }
        public int OngoingSessions { get; set; }
        public int CompletedSessions { get; set; }

        public List<SessionViewModel> NextSessions { get; set; } = new();
    }
}