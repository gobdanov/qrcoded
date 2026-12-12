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
        /// <summary>
        /// Авторизация пользователя по email и паролю.
        /// </summary>
        /// <returns>ID пользователя и секретный ключ.</returns>
        /// <response code="200">Успешная авторизация.</response>
        /// <response code="404">Пользователь не найден или неверный пароль.</response>
        [HttpPost]
        [Route("Authorization")]
        public ActionResult Authorization([FromBody] UserLoginDTO userLoginDTO)
        {
            try
            {
                Users user = _appDb.Users
                    .Where(x => x.Email == userLoginDTO.Email)
                    .Where(x => x.PasswordHash == SHA256.ComputeSHA256forPassword(userLoginDTO.Password))
                    .FirstOrDefault();

                if (user == null)
                {
                    return NotFound();
                }

                return Ok(new { id = user.Id, secretKey = SHA256.ComputeSHA256forSecretKey(user.PathToFaceImage) });
            }
            catch(Exception ex)
            {
                return Problem(detail:$"{ex.Message}",statusCode: 500);
            }
        }

        //метод должен быть выполнен на устройстве 
        [HttpPost]
        [Route("GenerateToken")]
        public ActionResult GenerateToken([FromBody] UserCreateTokenDTO userCreateTokenDTO)
        {
            int userId = userCreateTokenDTO.UserId;
            string secretKey = userCreateTokenDTO.SecretKey;
            DateTime now = DateTime.Now;

            long seconds = new DateTimeOffset(now.ToUniversalTime()).ToUnixTimeSeconds();

            string signature = SHA256.ComputeSHA256forSignature(userId.ToString() + ":" + seconds.ToString() + ":" + secretKey);

            string token = $"{userId}:{seconds}:{signature}";
            return Ok(new { token = token });
        }

        [HttpPost]
        [Route("ValidateToken")]
        public ActionResult ValidateToken(string token)
        {
            try
            {
                if (string.IsNullOrEmpty(token))
                {
                    throw new FormatException("токен не может быть пустым");
                }

                string[] parts = token.Split(':');

                if (parts.Length != 3)
                {
                    throw new FormatException("неправильный формат токена");
                }

                // берем части из токена
                int id = Convert.ToInt32(parts[0]);
                long seconds = Convert.ToInt32(parts[1]);
                string signature = parts[2];

                DateTime now = DateTime.Now;

                long secondsOnServer = new DateTimeOffset(now.ToUniversalTime()).ToUnixTimeSeconds();

                if (secondsOnServer - seconds > 15) 
                {
                    throw new TimeoutException();
                }

                //находим пользователя по айди из токена
                Users user = _appDb.Users.Where(x => x.Id == id).FirstOrDefault();

                if(user == null)
                {
                    throw new NullReferenceException($"пользователя с id={id} не существует");
                }

                //генерируем секретный ключ, который должен быть у пользователя на устройстве
                string secretKey = SHA256.ComputeSHA256forSecretKey(user.PathToFaceImage);

                //какая подпись будет у пользвателя внатуре
                string trueSignature = SHA256.ComputeSHA256forSignature(id.ToString()+":" + seconds.ToString() + ":" + secretKey);

                return Ok(new
                {
                    user_token = token,
                    server_generated_token = id + ":" + seconds + ":" + trueSignature
                });


            }
            catch (FormatException ex)
            {
                return BadRequest("неправильный формат токена");
            }
            catch (TimeoutException ex)
            {
                return BadRequest("прошло больше 15 секунд. обновите токен");
            }
        }
    }
}
