namespace SportsClubMini.Services.DTOs.Trainers
{
    public class TrainersIndexDto
    {
        public Guid TrainerId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string ClubName { get; set; } = string.Empty;
        public string SportName { get; set; } = string.Empty;
    }
}
