using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using qrcoded.Classes;
using qrcoded.Models;
using qrcoded.Models.DTO;
using System.Security.Cryptography.X509Certificates;

namespace qrcoded.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        public AppDbContext _appDb = new AppDbContext();
        [HttpPost]
        public ActionResult Authorization([FromBody] UserLoginDTO userLoginDTO)
        {
            Users user = _appDb.Users.Where(x => x.Email == userLoginDTO.Email).Where(x => x.PasswordHash == SHA256.ComputeSHA256forPassword(userLoginDTO.Password)).FirstOrDefault();

            if(user == null)
            {
                return NotFound();
            }

            string secretKeyForUser = user.PathToFaceImage;
            
            return Ok(new {id = user.Id, secretKey = SHA256.ComputeSHA256forSecretKey(secretKeyForUser) });

        }
    }
}
