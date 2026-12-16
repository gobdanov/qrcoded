namespace client.Models.DTO
{
    public class UserApiDto
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Surname { get; set; }
        public string? Lastname { get; set; }
        public string? Email { get; set; }
        public string? Group { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public int? Role { get; set; }
        public int? SystemRole { get; set; }
    }
}
