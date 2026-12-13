using Microsoft.AspNetCore.Mvc;
using qrcoded.Models;
using qrcoded.Models.DTO;
using System.Net;

namespace qrcoded.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DbUpdateController : ControllerBase
    {
        [HttpPost]
        [Route("GetDataFromTables")]
        public ActionResult GetDataFromTables([FromBody] UserLoginDTO userLoginDTO)
        {
            //студенты
            HttpWebRequest request = (HttpWebRequest)HttpWebRequest.Create("https://адрес-константина");
            HttpWebResponse response = (HttpWebResponse)request.GetResponse();
            string responseMessage = new StreamReader(response.GetResponseStream()).ReadToEnd();

            List<>
        }
    }
}
