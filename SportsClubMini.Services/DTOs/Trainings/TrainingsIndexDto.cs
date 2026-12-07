namespace SportsClubMini.Services.DTOs.Trainings
{
    public class TrainingsIndexDto
    {
        public Guid TrainingId { get; set; }
        public string Title { get; set; } = string.Empty;
        public DateTime StartTime { get; set; }
        public int DurationMinutes { get; set; }
        public int MaxParticipants { get; set; }
        public string TrainerName { get; set; } = string.Empty;
        public string ClubName { get; set; } = string.Empty;
        public string SportName { get; set; } = string.Empty;
    }
}
