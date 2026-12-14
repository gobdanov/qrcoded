using System;

namespace common.Models
{
    public class Users
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string Lastname { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Group { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public bool HaveAccess { get; set; }
        public enum RoleEnum { Student, Staff, Teacher }
        public RoleEnum Role { get; set; }
        public enum SystemRoleEnum { User, Admin, Scanner}
        public SystemRoleEnum SystemRole { get; set; }
        public bool IsDermitoryResident { get; set; }
        public bool InDermitory { get; set; }
        public string PathToFaceImage { get; set; }
    }
}
