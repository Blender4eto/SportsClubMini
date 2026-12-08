namespace SportsClubMini.Services.DTOs.Trainers
{
    public class TrainerCreateDto
    {
        public string Name { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public Guid ClubId { get; set; }
        public Guid SportId { get; set; }
    }
}
