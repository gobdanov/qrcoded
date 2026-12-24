namespace client.Models.DTO
{
    public class LogApiDto
    {
        public int Id { get; set; }
        public int? UserId { get; set; }
        public DateTime DateOfAction { get; set; }
        public string? CabinetId { get; set; }
        public string Description { get; set; }
        public string Action { get; set; } = string.Empty;
    }
}
