namespace qrcoded.Models.DTO
{
    public class UserCreateTokenDTO
    {
        public int UserId { get; set; }
        public string SecretKey { get; set; }
    }
}
