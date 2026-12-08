namespace SportsClubMini.Services.DTOs.Trainings
{
    public class TrainingCreateDto
    {
        public string Title { get; set; } = string.Empty;
        public DateTime StartTime { get; set; }
        public int DurationMinutes { get; set; }
        public int MaxParticipants { get; set; }
        public Guid TrainerId { get; set; }
    }
}
