using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using qrcoded.Classes;
using common.Models;
using common.Models.DTO;
using System.Security.Cryptography.X509Certificates;

namespace qrcoded.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private AppDbContext _appDb = new AppDbContext();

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
                    return Unauthorized();
                }

                return Ok(new { 
                    id = user.Id,
                    secretKey = SHA256.ComputeSHA256forSecretKey(user.PathToFaceImage),
                    role = user.SystemRole,
                    FIO = user.Surname +" "+ user.Name + " " + user.Lastname});
            }
            catch(Exception ex)
            {
                return Problem(detail:$"{ex.Message}",statusCode: 500);
            }
        }

        [HttpPost]
        [Route("RegDebug")]
        public ActionResult Reg([FromBody] Users NEW_user)
        {
            try
            {
                NEW_user.PasswordHash = SHA256.ComputeSHA256forPassword(NEW_user.PasswordHash);
                _appDb.Users.Add(NEW_user);
                _appDb.SaveChanges();

                return Ok(NEW_user);
            }
            catch (Exception ex)
            {
                return Problem(detail: $"{ex.Message}", statusCode: 500);
            } //добавил
        }

        /// <summary>
        /// Метод, имитирующий генерацию токена на устройстве.
        /// </summary>
        /// <returns>Токен, действующий 15 секунд.</returns>
        /// <response code="200">Токен сгенерирован.</response>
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


        /// <summary>
        /// Метод, подтверждающий токен.
        /// </summary>
        /// <returns>Решение о том, валиден ли токен и сообщение.</returns>
        /// <response code="200">Токен подтвержден.</response>
        /// <response code="401">Токен не подтвержден.</response>
        /// <response code="404">Пользователь не найден.</response>
        /// <response code="200">Токен подтвержден.</response>
        [HttpPost]
        [Route("ValidateToken")]
        public ActionResult ValidateToken([FromBody] TokenRequestDTO tokenRequestDTO)
        {
            try
            {
                if (string.IsNullOrEmpty(tokenRequestDTO.Token))
                {
                    throw new FormatException("токен не может быть пустым");
                }

                string[] parts = tokenRequestDTO.Token.Split(':');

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

                if (user == null)
                {
                    throw new NullReferenceException();
                }

                //генерируем секретный ключ, который должен быть у пользователя на устройстве
                string secretKey = SHA256.ComputeSHA256forSecretKey(user.PathToFaceImage);

                //какая подпись будет у пользвателя внатуре
                string trueSignature = SHA256.ComputeSHA256forSignature(id.ToString() + ":" + seconds.ToString() + ":" + secretKey);

                string server_generated_token = id + ":" + seconds + ":" + trueSignature;

                if (tokenRequestDTO.Token == server_generated_token)
                {
                    return Ok(new 
                    {
                        response = true,
                        detail = "Токен успешно подтвержден",
                        userId = user.Id,
                        Name = user.Name,
                        Lastname = user.Lastname,
                        Surname = user.Surname,
                        Group = user.Group,
                        BirthDate = user.DateOfBirth,
                        Role = user.Role.ToString(),
                        Date = DateTime.Now


                    });
                }
                else
                {
                    return Problem(
                    title: "Пользователь не был авторизован",
                    detail: "Токен не был подтвержден",
                    statusCode: 401);
                }
            }
            catch (FormatException ex)
            {
                return Problem(
                    title: "Токен имеет неверный формат",
                    detail: "Токен, отправленный пользователем, имеет неверный формат. формат: <id пользователя>:<кол-во сек с 1979>:<соль>",
                    statusCode: 404);
            }
            catch (TimeoutException ex)
            {
                return Problem(
                    title:"Время действия токена вышло",
                    detail: "Время, с того момента, когда токен был создан превысило 15 секунд",
                    statusCode: 422);
            }
            catch (NullReferenceException ex)
            {
                return Problem(
                    title: "Пользователь не найден",
                    detail: "Пользователь с айди, указанным в токене, не найден",
                    statusCode: 404);
            }
        }
    }
}
