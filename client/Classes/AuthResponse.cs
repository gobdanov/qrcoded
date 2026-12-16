namespace client.Classes
{
    public class AuthResponse
    {
        public int Id { get; set; }
        public string SecretKey { get; set; } = string.Empty;
        public int Role { get; set; }
        public string FIO { get; set; } = string.Empty;
    }
}
