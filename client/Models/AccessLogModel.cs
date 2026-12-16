namespace client.Models
{
    public class AccessLogModel
    {
        public DateTime Timestamp { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string GroupName { get; set; } = string.Empty;
        public string Object { get; set; } = string.Empty;
        public bool IsAllowed { get; set; }
        public string Comment { get; set; } = string.Empty;
    }
}
