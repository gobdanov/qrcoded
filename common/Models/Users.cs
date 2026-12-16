using System;

namespace common.Models
{
    public class Users //делаем следующие поля для:
    {
        public int Id { get; set; } // сканера, препода и студента
        public string Name { get; set; } = null; //препода и студента
        public string Surname { get; set; } = null; //препода и студента
        public string Lastname { get; set; } = null; //препода и студента
        public Nullable<DateTime> DateOfBirth { get; set; } = null; //препода и студента
        public string Group { get; set; } = null;  //студента
        public string Email { get; set; }//сканера, препода и студента
        public string PasswordHash { get; set; } //сканера, препода и студента
        public Nullable<bool> HaveAccess { get; set; } = null; //препода и студента
        public enum RoleEnum { Student, Staff, Teacher }
        public Nullable<RoleEnum> Role { get; set; } = null; // препода и студента
        public enum SystemRoleEnum { User, Admin, Scanner} 
        public SystemRoleEnum SystemRole { get; set; } // сканера, препода и студента
        public Nullable<bool> IsDermitoryResident { get; set; } = null; //студента
        public Nullable<bool> InDermitory { get; set; } = null;//студента
        public string PathToFaceImage { get; set; } = null;// препода и студента
    }
}
