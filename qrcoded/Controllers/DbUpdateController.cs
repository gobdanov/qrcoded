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
        public ActionResult GetDataFromTables([FromBody] UserLoginDTO userLoginDTO)
        {
            try
            {
                List<Users> usersInOtherTables = new List<Users>();
                /*
                 ДАННЫЕ ОТ КОНСТАНТИНА<3
                string AdminToken = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiIxMiIsImh0dHA6Ly9zY2hlbWFzLnhtbHNvYXAub3JnL3dzLzIwMDUvMDUvaWRlbnRpdHkvY2xhaW1zL25hbWVpZGVudGlmaWVyIjoiMTIiLCJodHRwOi8vc2NoZW1hcy54bWxzb2FwLm9yZy93cy8yMDA1LzA1L2lkZW50aXR5L2NsYWltcy9lbWFpbGFkZHJlc3MiOiJiYWxlY29yZWRAZ21haWwuY29tIiwiaHR0cDovL3NjaGVtYXMubWljcm9zb2Z0LmNvbS93cy8yMDA4LzA2L2lkZW50aXR5L2NsYWltcy9yb2xlIjoiQWRtaW4iLCJodHRwOi8vc2NoZW1hcy54bWxzb2FwLm9yZy93cy8yMDA1LzA1L2lkZW50aXR5L2NsYWltcy9uYW1lIjoiMTIzIDEyMyAxMjMiLCJqdGkiOiIzZjIzNDY0YS02MTQ1LTQyZjUtOGU5OS1lNGY2ZmI5Mjg4YTAiLCJleHAiOjE3OTc1NzMyMjQsImlzcyI6IkFkbWlzc2lvbnMuQXBpIiwiYXVkIjoiQWRtaXNzaW9ucy5DbGllbnQifQ.jmPJmifyFVd2mNgO1SBOROXukuc74fwFpVktj32nZyw";
                //студенты
                HttpWebRequest request = (HttpWebRequest)HttpWebRequest.Create("https://lx7dfnh2-5080.euw.devtunnels.ms/api/Students");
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
                */

                /*
                 ДАННЫЕ ОТ МАТВЕЯ
                 */


                HttpWebRequest request = (HttpWebRequest)HttpWebRequest.Create("http://10.111.66.32:5001/api/Rooms");

                HttpWebResponse response = (HttpWebResponse)request.GetResponse();
                string responseMessage = new StreamReader(response.GetResponseStream()).ReadToEnd();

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

                List<common.Models.Users> UsersList = new List<common.Models.Users>();



                foreach (var i in EmployementsList)
                {
                    common.Models.Users newUser = new common.Models.Users
                    {
                        Name = i.FirstName,
                        Surname = i.MiddleName,
                        Lastname = i.LastName,
                        Email = i.Email,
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
