namespace client.Classes
{
    public class ValidateSuccessResponse
    {
        public bool Response { get; set; }
        public string Detail { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public int UserId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Lastname { get; set; } = string.Empty;
        public string Surname { get; set; } = string.Empty;
        public string Group { get; set; } = string.Empty;
        public DateTime BirthDate { get; set; }
        public string Role { get; set; } = string.Empty;
        public string? PhotoPath { get; set; }
        public DateTime Date { get; set; }
    }
}
