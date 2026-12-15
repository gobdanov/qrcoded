using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace common.Models.OtherAPIs.Staff
{
    public class Staff
    {
        public int EmployeeId { get; set; }
        public int UserId { get; set; }
        public int ApplicationId { get; set; }
        public string PositionName { get; set; }
        public string PersonnelNumber { get; set; }
        public string EmploymentStatus { get; set; }
        public string EmploymentType { get; set; }
        public DateTime HireDate { get; set; }
        public DateTime DismissialDate { get; set; }
        public int Salary { get; set; }
        public string Notes { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public User User { get; set; }














    }
}
