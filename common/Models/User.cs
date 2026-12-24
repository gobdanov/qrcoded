namespace common.Models
{
    public class User
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        // Добавьте другие необходимые поля, например:
        // public string Email { get; set; }
        // public string Group { get; set; }
        // public DateTime DateOfBirth { get; set; }
        // public int Role { get; set; }
        public int CabinetId { get; set; } // Добавлено для связи с кабинетом
    }
}
