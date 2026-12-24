namespace client.Models
{
    public class AccessLogModel
    {
        public DateTime Timestamp { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string GroupName { get; set; } = string.Empty;
        public string Object { get; set; } = string.Empty;
        public Nullable<bool> IsAllowed { get; set; } = null;
        public string Comment { get; set; } = string.Empty;
    }
}
