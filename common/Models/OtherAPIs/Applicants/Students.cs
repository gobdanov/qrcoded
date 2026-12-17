using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace common.Models.OtherAPIs.Applicants
{
    public class Students
    {
        /*
    "id": 7,
    "userId": 9,
    "fullName": "1 1 1",
    "email": "alexshashin.2023@gmail.com",
    "phone": "1",
    "isStudent": true,
    "livesInDormitory": true,
    "groupId": null,
    "groupName": null
         */
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Fullname { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public bool IsStudent { get; set; }
        public bool LivesInDormitory { get; set; }
        public Nullable<int> GroupId { get; set; } = null;
        public string GroupName { get; set; } = null;

    }
}
