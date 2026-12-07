namespace SportsClubMini.Services.DTOs.Sports
{
    public class SportsIndexDto
    {
        public Guid SportId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int ClubsCount { get; set; }
    }
}
