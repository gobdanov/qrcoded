using common.Models;
using common.Models.DTO;
using common.Models.OtherAPIs.Applicants;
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
        /*
        [HttpPost]
        [Route("GetDataFromTables")]
        public ActionResult GetDataFromTables([FromBody] UserLoginDTO userLoginDTO)
        {
            
            //студенты
            HttpWebRequest request = (HttpWebRequest)HttpWebRequest.Create("https://адрес-константина");
            HttpWebResponse response = (HttpWebResponse)request.GetResponse();
            string responseMessage = new StreamReader(response.GetResponseStream()).ReadToEnd();

            List<Applicants> applicantsList = JsonConvert.DeserializeObject<List<Applicants>>(responseMessage);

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
