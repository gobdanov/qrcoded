using common.Models;
using common.Models.DTO;
using common.Models.OtherAPIs.Applicants;
using common.Models.OtherAPIs.Rooms;
using common.Models.OtherAPIs.StaffAndTeachers;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using qrcoded.Classes;
using System.Net;

namespace qrcoded.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DbUpdateController : ControllerBase
    {
        private AppDbContext _appDb = new AppDbContext();
        [HttpPost]
        [Route("GetDataFromTables")]
        public ActionResult GetDataFromTables()
        {
            try
            {

                /*
                 ДАННЫЕ ОТ константина <3
                 */
                List<Users> usersInOtherTables = new List<Users>();

                string AdminToken = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiIxMSIsImh0dHA6Ly9zY2hlbWFzLnhtbHNvYXAub3JnL3dzLzIwMDUvMDUvaWRlbnRpdHkvY2xhaW1zL25hbWVpZGVudGlmaWVyIjoiMTEiLCJodHRwOi8vc2NoZW1hcy54bWxzb2FwLm9yZy93cy8yMDA1LzA1L2lkZW50aXR5L2NsYWltcy9lbWFpbGFkZHJlc3MiOiJmaWdtYW1lbjQyQGdtYWlsLmNvbSIsImh0dHA6Ly9zY2hlbWFzLm1pY3Jvc29mdC5jb20vd3MvMjAwOC8wNi9pZGVudGl0eS9jbGFpbXMvcm9sZSI6IkFkbWluIiwiaHR0cDovL3NjaGVtYXMueG1sc29hcC5vcmcvd3MvMjAwNS8wNS9pZGVudGl0eS9jbGFpbXMvbmFtZSI6ItCd0LXRgtGDINCc0YPRgNC30LjQuiDQkdCw0YDRgdC40LrQvtCy0LjRhyIsImp0aSI6IjM4MjdkOTg5LTlhMGMtNDAwYi05MDQwLTJjODRlZTRjODRhNyIsImV4cCI6MTc5NzY3ODM5MywiaXNzIjoiQWRtaXNzaW9ucy5BcGkiLCJhdWQiOiJBZG1pc3Npb25zLkNsaWVudCJ9.jYrsDUNIkvTs8LVPfYHaaCuApMz4ulKLUBIazbLt_Sg";
                //студенты
                HttpWebRequest request = (HttpWebRequest)HttpWebRequest.Create("https://fv4pvk8g-5080.euw.devtunnels.ms/api/Students");
                request.Headers.Add("Authorization", $"Bearer {AdminToken}");
                HttpWebResponse response = (HttpWebResponse)request.GetResponse();
                string responseMessage = new StreamReader(response.GetResponseStream()).ReadToEnd();

                List<Students> StudentsList = JsonConvert.DeserializeObject<List<Students>>(responseMessage);

                List<common.Models.Users> UsersList = new List<common.Models.Users>();

                foreach (var i in StudentsList)
                {
                    common.Models.Users newUser = new common.Models.Users
                    {
                        Name = i.Fullname.Split(' ')[1],
                        Surname = i.Fullname.Split(' ')[0],
                        Lastname = i.Fullname.Split(' ')[2],
                        Email = i.Email,
                        HaveAccess = true,
                        Role = common.Models.Users.RoleEnum.Student,
                        IsDermitoryResident = i.LivesInDormitory,
                        Group = i.GroupName
                    };

                    var user = _appDb.Users.Where(x => x.Email == i.Email).FirstOrDefault();
                    if (user == null)
                    {
                        UsersList.Add(newUser);
                        _appDb.Users.Add(newUser);
                    }
                usersInOtherTables.Add(newUser);
                }

                /*
                 ДАННЫЕ ОТ МАТВЕЯ
                 */


                 request = (HttpWebRequest)HttpWebRequest.Create("http://10.111.66.32:5001/api/Rooms");

                 response = (HttpWebResponse)request.GetResponse();
                 responseMessage = new StreamReader(response.GetResponseStream()).ReadToEnd();

                List<Room> RoomsList = JsonConvert.DeserializeObject<List<Room>>(responseMessage);

                List<common.Models.Object> Objects = new List<common.Models.Object>();

                foreach (var i in RoomsList)
                {
                    common.Models.Object obj = new common.Models.Object
                    {
                        Id = i.Number
                    };

                    var objectt = _appDb.Objects.Where(x => x.Id == i.Number).FirstOrDefault();
                    if (objectt == null)
                    {
                        Objects.Add(obj);
                        _appDb.Objects.Add(obj);
                    }
                }

                request = (HttpWebRequest)HttpWebRequest.Create("http://10.111.66.32:5150/api/integration/employees/full");
                response = (HttpWebResponse)request.GetResponse();
                responseMessage = new StreamReader(response.GetResponseStream()).ReadToEnd();

                List<StaffAndTeachers> EmployementsList = JsonConvert.DeserializeObject<List<StaffAndTeachers>>(responseMessage);

                foreach (var i in EmployementsList)
                {
                    common.Models.Users newUser = new common.Models.Users
                    {
                        Name = i.FirstName,
                        Surname = i.MiddleName,
                        Lastname = i.LastName,
                        Email = i.Email,
                        HaveAccess = true
                    };
                    if(i.Position.ToLower() != "преподаватель")
                    {
                        newUser.Role = Users.RoleEnum.Staff;
                    }
                    else
                    {
                        newUser.Role = Users.RoleEnum.Teacher;
                    }

                    var user = _appDb.Users.Where(x => x.Email == i.Email).FirstOrDefault();
                    if (user == null)
                    {
                        UsersList.Add(newUser);
                        _appDb.Users.Add(newUser);
                    }
                    usersInOtherTables.Add(newUser);
                }

                _appDb.SaveChanges();

                List<Users> listOfUsersInMyDB = _appDb.Users.ToList();

                // 3. Собираем нормализованные Email из внешних таблиц
                var externalEmails = usersInOtherTables
                    .Where(u => !string.IsNullOrWhiteSpace(u.Email))
                    .Select(u => u.Email.Trim().ToLowerInvariant())
                    .ToHashSet();

                // 4. Выбираем пользователей из вашей БД, чьих Email нет во внешних таблицах
                var res = listOfUsersInMyDB
                    .Where(u => string.IsNullOrWhiteSpace(u.Email) ||
                                !externalEmails.Contains(u.Email.Trim().ToLowerInvariant()))
                    .ToList();

                // 5. Меняем поле HaveAccess напрямую (объекты уже отслеживаются EF Core)
                foreach (var user in res)
                {
                    user.HaveAccess = false;
                }

                List<Users> listOfUsersInMyDBWithoutPwd = listOfUsersInMyDB.Where(x=>x.PasswordHash == null).ToList();

                _appDb.SaveChanges();

                return Ok(new
                {
                    Message = "данные обновлены",
                    UsersInOtherTables = usersInOtherTables,
                    UsersInMyDB = listOfUsersInMyDB,
                    UpdatedUsers = res,
                    UpdatedRooms = RoomsList
                });
            }
            catch(Exception ex)
            {
                return BadRequest(ex.Message);
            }
            /*
            //персонал
            request = (HttpWebRequest)HttpWebRequest.Create("https://адрес-данила");
            response = (HttpWebResponse)request.GetResponse();
            responseMessage = new StreamReader(response.GetResponseStream()).ReadToEnd();

            

            List<Staff> staffList = JsonConvert.DeserializeObject<List<Staff>>(responseMessage);

            //преподы
            request = (HttpWebRequest)HttpWebRequest.Create("https://адрес-матвея");
            response = (HttpWebResponse)request.GetResponse();
            string responseMessage = new StreamReader(response.GetResponseStream()).ReadToEnd();

            List<Teachers> applicantsList = JsonConvert.DeserializeObject<List<Teachers>>(responseMessage);

            foreach(var applicant in applicantsList)
            {
                common.Models.Users new_User = new common.Models.Users
                {
                    Name = applicant.FirstName,
                    Surname = applicant.MiddleName,
                    Lastname = applicant.LastName,
                    DateOfBirth = applicant.BirthDate,
                    
                    Group = applicant.
                };
                _appDb.Users.Add(a)
            }
           

    }
         */
        }
    }
}
