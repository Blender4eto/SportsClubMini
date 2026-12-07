namespace SportsClubMini.Services.DTOs.SportClubs
{
    public class SportClubsIndexDto
    {
        public Guid ClubId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public List<string> SportNames { get; set; } = new List<string>();
    }
}
