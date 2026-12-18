using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace common.Models.OtherAPIs.StaffAndTeachers
{
    public class StaffAndTeachers
    {
        /*
         "employeeId": 1,
    "userId": 2,
    "applicationId": 1,
    "fullName": "Закурин Данил",
    "lastName": "Закурин",
    "firstName": "Данил",
    "middleName": "",
    "email": "test@mail.ru",
    "phone": "89922319101",
    "position": "Администратор",
    "personnelNumber": null,
    "employmentStatus": "Принят на работу",
    "employmentType": "Полная занятость",
    "hireDate": "2026-12-14",
    "contractEndDate": null,
    "dismissalDate": null,
    "salary": null,
    "notes": null,
    "createdAt": "2026-12-14T09:15:26",
    "updatedAt": "2026-12-14T09:15:26"
         */

        public int EmployeeId { get; set; }
        public int UserId { get; set; }
        public int ApplicationId { get; set; }
        public string Fullname { get; set; }
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; } = null;
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Position { get; set; }
        public string PersonnelNumber { get; set; } = null;
        public string EmploymentStatus { get; set; }
        public string EmploymentType { get; set; }
        public Nullable<DateTime> HireDate { get; set; } = null;
        public Nullable<DateTime> ContractEndDate { get; set; } = null;
        public Nullable<DateTime> DismissalDate { get; set; } = null;
        public Nullable<double> Salary { get; set; } = null;
        public string Notes { get; set; } = null;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
