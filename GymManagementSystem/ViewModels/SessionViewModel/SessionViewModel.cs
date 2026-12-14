namespace GymManagementSystem.ViewModels.SessionViewModels
{
    public class SessionViewModel
    {
        public int Id { get; set; }
        public string Description { get; set; } = default!;
        public int Capacity { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int TrainerId { get; set; }
        public string TrainerName { get; set; } = default!;
        public string TrainerSpecialty { get; set; } = default!;

        public string Status =>
            StartDate > DateTime.Now ? "Upcoming" :
            (EndDate < DateTime.Now ? "Completed" : "Ongoing");

        public string DurationText
        {
            get
            {
                var span = EndDate - StartDate;
                return span.TotalHours >= 1
                    ? $"{span.TotalHours:0.#} hrs"
                    : $"{(int)span.TotalMinutes} mins";
            }
        }
    }
}