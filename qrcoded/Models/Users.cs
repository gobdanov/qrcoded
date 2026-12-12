namespace qrcoded.Models
{
    public class Users
    {
        /// <summary>
        /// уникальный идентификатор пользователя
        /// </summary>
        /// <example>103</example>
        public int Id { get; set; }
        /// <summary>
        /// имя пользователя
        /// </summary>
        ///<example>Иван</example>
        public string Name { get; set; }
        /// <summary>
        /// фамлия пользователя
        /// </summary>
        /// <example>Иванов</example>
        public string Surname { get; set; }
        /// <summary>
        /// отчество пользователя
        /// </summary>
        /// <example>Иванович</example>
        public string Lastname { get; set; }
        /// <summary>
        /// дата рождения пользователя
        /// </summary>
        /// /// <example>2007-05-01</example>
        public DateTime DateOfBirth { get; set; }
        /// <summary>
        /// группа пользователя 
        /// </summary>
        /// <example>2007-05-01</example>
        public string Group { get; set; }
        /// <summary>
        /// группа пользователя 
        /// </summary>
        /// <example>ИСП-23-1</example>
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public bool HaveAccess { get; set; }
        public enum RoleEnum { Student, Staff, Teacher }
        public RoleEnum Role { get; set; }
        public enum SystemRoleEnum { Admin, User }
        public SystemRoleEnum SystemRole { get; set; }
        public bool IsDermitoryResident { get; set; }
        public bool InDermitory { get; set; }
        public string PathToFaceImage { get; set; }
    }
}
