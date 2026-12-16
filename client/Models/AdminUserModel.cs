namespace client.Models
{
    public class AdminUserModel
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = "Студент";
        public string GroupName { get; set; } = string.Empty;
        public DateTime? BirthDate { get; set; }
        public string Login { get; set; } = string.Empty;
    }
}
