namespace client.Classes
{
    public class ScanResultViewModel
    {
        public bool IsAllowed { get; set; }
        public int UserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string RoleName { get; set; } = string.Empty;
        public string GroupName { get; set; } = string.Empty;
        public DateTime BirthDate { get; set; }
        public string PhotoUrl { get; set; } = string.Empty;
        public DateTime ScanTime { get; set; }
        public string Comment { get; set; } = string.Empty;
    }
}
