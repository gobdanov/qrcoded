namespace qrcoded.Models
{
    public class Users
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string Lastname { get; set; }
        public DateTime DateOfBirth { get; set; }
        public bool HaveAccess { get; set; }
        public enum Role { Student, Staff, Teacher }
        public enum SystemRole { Admin, User }
        public bool IsDermitoryResident { get; set; }
        public bool InDermitory { get; set; }
        public string PathToFaceImage { get; set; }
    }
}
