using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace common.Models.OtherAPIs.Staff
{
    public class User
    {
        public int UserId { get; set; }
        public string Login { get; set; }
        public bool MustChangePassword { get; set; }
        public int RoleId { get; set; }
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string MiddleName { get; set; }
        public string Phone { get; set; }
        public DateTime CreatedAt { get; set; }
        public Role Role { get; set; }
        public string Employee { get; set; }
    }
}
