namespace qrcoded.Models.OtherAPIs.Applicants
{
    public class Users
    {
        public int Id { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }
        public bool IsActive { get; set; }
        public DateOnly CreatedAt { get; set; }
    }
}
