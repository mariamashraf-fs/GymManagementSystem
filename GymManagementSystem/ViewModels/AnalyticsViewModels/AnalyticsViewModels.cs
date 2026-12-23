namespace GymManagementSystem.ViewModels.AnalyticsViewModels
{
    public class AnalyticsViewModels
    {
        public int TotalMembers { get; set; }
        public int ActiveMembers { get; set; }
        public int TotalTrainers { get; set; }
        public int ActivePlans { get; set; }
        public int UpcomingSessions { get; set; }
        public int OngoingSessions { get; set; }
        public int CompletedSessions { get; set; }

        public int TotalSessions { get{
                return UpcomingSessions + OngoingSessions + CompletedSessions;
        } }

        public int ActiveMembersPercentage { get {

                return TotalMembers == 0 ? 0 :(int) Math.Round((decimal)ActiveMembers / TotalMembers * 100);
            } }

    }
}
