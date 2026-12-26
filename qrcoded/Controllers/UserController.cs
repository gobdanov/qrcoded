using common.Models;
using common.Models.DTO;
using common.Models.OtherAPIs.Applicants;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using qrcoded.Classes;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using SHA256 = qrcoded.Classes.SHA256;

namespace qrcoded.Controllers
{
    /// <summary>
    /// Контроллер для управления пользователями, авторизации, сброса пароля и генерации/валидации QR-токенов.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private AppDbContext _appDb;
        private IConfiguration _config;
        public UserController(AppDbContext _appDb, IConfiguration _config)
        {
            this._appDb = _appDb;
            this._config = _config;
        }

        /// <summary>
        /// Получение списка всех зарегистрированных пользователей системы.
        /// </summary>
        /// <returns>Список пользователей <see cref="common.Models.Users"/>.</returns>
        /// <response code="200">Список пользователей успешно получен.</response>
        /// <response code="401">Список пользователей пуст или доступ запрещён.</response>
        /// <response code="500">Внутренняя ошибка сервера.</response>
        [HttpGet]
        [Route("GetAllUsers")]
        public ActionResult GetAllUsers()
        {
            //
            try
            {
                List<common.Models.Users> listUsers = _appDb.Users.ToList();

                if (listUsers == null)
                {
                    return Unauthorized();
                }

                return Ok(listUsers);
            }
            catch (Exception ex)
            {
                return Problem(detail: $"{ex.Message}", statusCode: 500);
            }
        }

        /// <summary>
        /// Обновление данных существующего пользователя в базе данных.
        /// </summary>
        /// <param name="id">Уникальный идентификатор редактируемого пользователя.</param>
        /// <param name="dto">Объект с обновленными данными пользователя (ФИО, группа, дата рождения, Email, роль).</param>
        /// <returns>Обновленный объект пользователя.</returns>
        /// <response code="200">Данные пользователя успешно обновлены.</response>
        /// <response code="404">Пользователь с указанным идентификатором не найден.</response>
        /// <response code="500">Внутренняя ошибка сервера при сохранении изменений в базе данных.</response>
        [HttpPut]
        [Route("UpdateUser/{id}")]
        public ActionResult UpdateUser(int id, [FromBody] UpdateUserDTO dto)
        {
            try
            {
                var user = _appDb.Users.FirstOrDefault(x => x.Id == id);
                if (user == null)
                {
                    return NotFound(new { detail = "Пользователь с указанным ID не найден" });
                }

                user.Surname = dto.Surname;
                user.Name = dto.Name;
                user.Lastname = dto.Lastname;
                user.Group = dto.Group;
                user.DateOfBirth = dto.DateOfBirth;
                user.Email = dto.Email;
                user.Role = (common.Models.Users.RoleEnum)dto.Role;

                Log newLog = new Log
                {
                    Action = "Обновление пользователя",
                    DateOfAction = DateTime.Now,
                    Description = $"Пользователь {user.Id} был обновлен",
                    UserId = user.Id
                };

                _appDb.Logs.Add(newLog);

                _appDb.SaveChanges();

                return Ok(user);
            }
            catch (Exception ex)
            {
                return Problem(detail: $"{ex.Message}", statusCode: 500);
            }
        }

        /// <summary>
        /// Удаление пользователя и связанных с ним записей доступа из базы данных по идентификатору.
        /// </summary>
        /// <param name="id">Уникальный идентификатор удаляемого пользователя.</param>
        /// <returns>Сообщение об успешном удалении.</returns>
        /// <response code="200">Пользователь успешно удален из базы данных.</response>
        /// <response code="404">Пользователь с указанным идентификатором не найден.</response>
        /// <response code="500">Ошибка при удалении пользователя (например, нарушение ограничений целостности БД).</response>
        [HttpDelete]
        [Route("DeleteUser/{id}")]
        public ActionResult DeleteUser(int id)
        {
            try
            {
                var user = _appDb.Users.FirstOrDefault(x => x.Id == id);
                if (user == null)
                {
                    return NotFound(new { detail = "Пользователь с указанным ID не найден" });
                }

                // Удаляем связанные права доступа к кабинетам, чтобы избежать ошибки внешнего ключа
                var accesses = _appDb.AccessToCabinet.Where(x => x.IdUser == id).ToList();
                if (accesses.Any())
                {
                    _appDb.AccessToCabinet.RemoveRange(accesses);
                }

                _appDb.Users.Remove(user);
                _appDb.SaveChanges();

                return Ok(new { detail = "Пользователь успешно удален" });
            }
            catch (Exception ex)
            {
                return Problem(detail: $"{ex.Message}", statusCode: 500);
            }
        }
        

        /// <summary>
        /// Авторизация пользователя по адресу электронной почты и паролю.
        /// </summary>
        /// <param name="userLoginDTO">Данные для входа (Email и пароль).</param>
        /// <returns>ID пользователя, секретный ключ для генерации токенов, системная роль и ФИО.</returns>
        /// <response code="200">Успешная авторизация.</response>
        /// <response code="401">Пользователь не найден или указан неверный пароль.</response>
        /// <response code="500">Внутренняя ошибка сервера.</response>
        [HttpPost]
        [Route("Authorization")]
        public ActionResult Authorization([FromBody] UserLoginDTO userLoginDTO)
        {
            try
            {
                common.Models.Users user = _appDb.Users
                    .Where(x => x.Email == userLoginDTO.Email)
                    .Where(x => x.PasswordHash == SHA256.ComputeSHA256forPassword(userLoginDTO.Password))
                    .FirstOrDefault();

                if (user == null)
                {
                    return Unauthorized();
                }

                Log newLog = new Log
                {
                    Action = "Авторизация",
                    DateOfAction = DateTime.Now,
                    Description = $"Пользователь авторизовался в системе",
                    UserId = user.Id
                };

                _appDb.Logs.Add(newLog);
                _appDb.SaveChanges();

                return Ok(new
                {
                    id = user.Id,
                    secretKey = SHA256.ComputeSHA256forSecretKey(user.PasswordHash),
                    role = user.SystemRole,
                    FIO = user.Surname + " " + user.Name + " " + user.Lastname
                });
            }
            catch (Exception ex)
            {
                return Problem(detail: $"{ex.Message}", statusCode: 500);
            }
        }



        /// <summary>
        /// Отладочная регистрация нового пользователя с хешированием пароля по алгоритму SHA-256.
        /// </summary>
        /// <param name="NEW_user">Объект нового пользователя.</param>
        /// <returns>Созданный объект пользователя с присвоенным ID.</returns>
        /// <response code="200">Пользователь успешно зарегистрирован.</response>
        /// <response code="500">Ошибка при сохранении пользователя в базу данных.</response>
        [HttpPost]
        [Route("RegDebug")]
        public ActionResult Reg([FromBody] common.Models.Users NEW_user)
        {
            try
            {
                NEW_user.PasswordHash = SHA256.ComputeSHA256forPassword(NEW_user.PasswordHash);
                _appDb.Users.Add(NEW_user);
                _appDb.SaveChanges();

                Log newLog = new Log
                {
                    Action = "Добавление пользователя",
                    DateOfAction = DateTime.Now,
                    Description = $"Добавлен пользователь {NEW_user.Surname.ToUpper()} {NEW_user.Name.ToUpper()} {NEW_user.Lastname.ToUpper()}",
                };

                _appDb.Logs.Add(newLog);
                _appDb.SaveChanges();

                return Ok(NEW_user);
            }
            catch (Exception ex)
            {
                return Problem(detail: $"{ex.Message}", statusCode: 500);
            } //добавил
        }

        /// <summary>
        /// Генерация временного токена доступа на клиентском устройстве (срок действия — 15 секунд).
        /// </summary>
        /// <param name="userCreateTokenDTO">ID пользователя и его секретный ключ.</param>
        /// <returns>Строка токена формата <c>{userId}:{unixSeconds}:{signature}</c>.</returns>
        /// <response code="200">Токен успешно сгенерирован.</response>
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
        /// Формирование и отправка 4-значного кода подтверждения на электронную почту для сброса пароля.
        /// </summary>
        /// <param name="dto">Объект, содержащий Email пользователя.</param>
        /// <returns>Сгенерированный код подтверждения и статус отправки.</returns>
        /// <response code="200">Код успешно сформирован и отправлен на почту.</response>
        /// <response code="404">Пользователь с указанной почтой не найден.</response>
        [HttpPost]
        [Route("SendResetCode")]
        public ActionResult SendResetCode([FromBody] ResetEmailDTO dto)
        {
            var user = _appDb.Users.FirstOrDefault(x => x.Email == dto.Email);
            if (user == null)
            {
                return NotFound(new { detail = "Пользователь с такой почтой не найден" });
            }

            // Генерируем 4-значный код (если подключите SMTP — отправляйте его здесь на dto.Email)
            string code = new Random().Next(1000, 9999).ToString();

            Mail MailHandler = new Mail();
            Mail.SendMessage($"код подтверждения смены пароля в сервисе QRCODED: {code}", user.Email);

            Log newLog = new Log
            {
                Action = "Запрос сброса пароля",
                DateOfAction = DateTime.Now,
                Description = $"Пользователь {user.Id} запросил сброс пароля"
            };

            _appDb.Logs.Add(newLog);
            _appDb.SaveChanges();

            return Ok(new { code = code, detail = "Код сформирован" });
        }

        /// <summary>
        /// Установка нового пароля пользователя с предварительным хешированием SHA-256.
        /// </summary>
        /// <param name="dto">Email пользователя и новый пароль.</param>
        /// <returns>Сообщение об успешном обновлении пароля.</returns>
        /// <response code="200">Пароль успешно обновлён.</response>
        /// <response code="404">Пользователь с указанным Email не найден.</response>
        [HttpPost]
        [Route("ResetPassword")]
        public ActionResult ResetPassword([FromBody] ResetPasswordDTO dto)
        {
            var user = _appDb.Users.FirstOrDefault(x => x.Email == dto.Email);
            if (user == null)
            {
                return NotFound(new { detail = "Пользователь не найден" });
            }


            // Хешируем новый пароль тем же методом, что и при авторизации/регистрации
            user.PasswordHash = SHA256.ComputeSHA256forPassword(dto.NewPassword);
            _appDb.SaveChanges();

            Log newLog = new Log
            {
                Action = "Сброс пароля",
                DateOfAction = DateTime.Now,
                Description = $"Пользователь {user.Id} сбросил пароля"
            };

            _appDb.Logs.Add(newLog);
            _appDb.SaveChanges();

            return Ok(new { detail = "Пароль успешно обновлён" });
        }
        /// <summary>
        /// Установка паролей для пользователей, чье поле пароля пустое.
        /// </summary>
        /// <returns>Список состоящий из пользователей и паролей для этих пользователей.</returns>
        /// <response code="200">Список возвращен.</response>
        /// <response code="500">Ошибка сервера.</response>
        [HttpPatch]
        [Route("GetPasswordsForNullable")]
        public ActionResult GetPasswordsForNullable()
        {
            try
            {
                string symbols = "QWERTYUIOPASDFGHJKLZXCVBNMqwertyuiopasdfghjklzxcvbnm1234567890!@&*";
                int SymLength = symbols.Length-1;

                List<Users> usersWithoutPassword = _appDb.Users.Where(x => x.PasswordHash == null).ToList();

                int pwdLength = 10;

                var bytes = new byte[pwdLength];

                List<string> pwds = new List<string>();

                string userPwd = "";
                for (int i = 0; i < usersWithoutPassword.Count; i++)
                {
                    RandomNumberGenerator.Fill(bytes);

                    userPwd = "";
                    for (int j = 0; j < pwdLength; j++)
                    {
                        userPwd += $"{symbols[bytes[j] % SymLength]}";
                    }
                    pwds.Add(userPwd);
                }

                List<PwdForNullUsersDTO> returnedList = new List<PwdForNullUsersDTO>();

                int count = 0;
                foreach (var i in usersWithoutPassword)
                {
                    i.PasswordHash = SHA256.ComputeSHA256forPassword(pwds[count]);
                    
                    returnedList.Add(new PwdForNullUsersDTO { User = i, Password = pwds[count] });

                    count++;
                }

                _appDb.SaveChanges();

                return Ok(returnedList);


            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        /// <summary>
        /// Проверка подлинности QR-токена, срока его жизни и прав доступа пользователя к кабинету, записывает результат попытки таблицу логов.
        /// </summary>
        /// <param name="tokenRequestDTO">Токен из QR-кода и идентификатор проверяемого кабинета.</param>
        /// <returns>Информация о пользователе и разрешение прохода при успешной проверке.</returns>
        /// <response code="200">Токен подтвержден, доступ в кабинет разрешён.</response>
        /// <response code="401">Подпись токена недействительна, доступ запрещён.</response>
        /// <response code="404">Неверный формат токена, либо пользователь/кабинет не найдены.</response>
        /// <response code="422">Время действия токена истекло (прошло более 15 секунд).</response>
        /// <response code="500">У пользователя нет прав доступа к кабинету или произошла внутренняя ошибка.</response>
        [HttpPost]
        [Route("ValidateToken")]
        public ActionResult ValidateToken([FromBody] TokenRequestDTO tokenRequestDTO)
        {
            common.Models.Users user = new common.Models.Users();
            Log newLog = new Log
            {
                DateOfAction = DateTime.Now,
                Action = ""
            };
            try
            {
                //проверка на наличие токена в запросе
                if (string.IsNullOrEmpty(tokenRequestDTO.Token))
                {
                    throw new FormatException("токен не может быть пустым");
                }

                //проверка на наличие айди кабинета в запросе
                if (string.IsNullOrEmpty(tokenRequestDTO.CabinetId))
                {
                    throw new FormatException("кабинет не может быть пустым");
                }

                //разделение токена на часли
                string[] parts = tokenRequestDTO.Token.Split(':');

                //проверка на формат токена
                if (parts.Length != 3)
                {
                    throw new FormatException("неправильный формат токена");
                }

                int id = Convert.ToInt32(parts[0]);
                long seconds = Convert.ToInt32(parts[1]);
                string signature = parts[2];

                //поиск пользователя по айди из токена
                user = _appDb.Users.Where(x => x.Id == id).FirstOrDefault();

                if (user == null)
                {
                    throw new NullReferenceException();
                }

                //в лог вписываем айди пользователя
                newLog.UserId = user.Id;

                //проверяем имеет ли доступ пользователь в принципе
                if (user.HaveAccess == false) 
                {
                    throw new UnauthorizedAccessException();
                }

                //поиск кабинета по айди из запроса
                common.Models.Object cab = _appDb.Objects.Where(x => x.Id == tokenRequestDTO.CabinetId).FirstOrDefault();

                if (cab == null)
                {
                    throw new NullReferenceException("кабинет не найден");
                }

                newLog.CabinetId = tokenRequestDTO.CabinetId;

                //перевод текущей даты в unixtime
                DateTime now = DateTime.Now;
                long secondsOnServer = new DateTimeOffset(now.ToUniversalTime()).ToUnixTimeSeconds();

                //если время в токене и время на сервере отличаются более, чем на 15сек
                if (secondsOnServer - seconds > 15)
                {
                    throw new TimeoutException();
                }
                
                //генерируем секретный ключ, который должен быть у пользователя на устройстве
                string secretKey = SHA256.ComputeSHA256forSecretKey(user.PasswordHash);

                //какая подпись будет у пользвателя внатуре
                string trueSignature = SHA256.ComputeSHA256forSignature(id.ToString() + ":" + seconds.ToString() + ":" + secretKey);
                string server_generated_token = id + ":" + seconds + ":" + trueSignature;

                //проверяем есть ли доступ у пользователя к кабинету
                List<AccessToCabinet> ATC = _appDb.AccessToCabinet.Where(x => x.IdUser == user.Id).ToList();

                bool flag = false;
                foreach (var i in ATC)
                {
                    if (i.IdCabinet == tokenRequestDTO.CabinetId)
                    {
                        flag = true;
                    }
                }
                if (!flag)
                {
                    throw new Exception("пользователь не имеет доступа к кабинету");
                }

                if (tokenRequestDTO.Token == server_generated_token)
                {
                    newLog.Action = "Проход успешно";
                    return Ok(new
                    {
                        response = true,
                        detail = "Токен успешно подтвержден",
                        message = "",
                        userId = user.Id,
                        Name = user.Name,
                        Lastname = user.Lastname,
                        Surname = user.Surname,
                        Group = user.Group,
                        BirthDate = user.DateOfBirth,
                        Role = user.Role.ToString(),
                        PhotoPath = user.PathToFaceImage,
                        Date = DateTime.Now
                    });
                }
                else
                {
                    newLog.Action = "Проход заблокирован";
                    newLog.Description = "Токен не был подтвержден";
                    return StatusCode(401, new
                    {
                        response = false,
                        detail = "Токен не был подтвержден",
                        message = "",
                        userId = user.Id,
                        Name = user.Name,
                        Lastname = user.Lastname,
                        Surname = user.Surname,
                        Group = user.Group,
                        BirthDate = user.DateOfBirth,
                        Role = user.Role.ToString(),
                        PhotoPath = user.PathToFaceImage,
                        Date = DateTime.Now
                    });
                }
            }
            catch (FormatException ex)
            {
                newLog.Action = "Проход заблокирован";
                newLog.Description = "Токен имел неверный формат";

                return StatusCode(404, new
                {
                    response = false,
                    detail = "Токен имеет неверный формат",
                    message = "Токен, отправленный пользователем, имеет неверный формат. формат: <id пользователя>:<кол-во сек с 1979>:<соль>",
                    userId = user.Id,
                    Name = user.Name,
                    Lastname = user.Lastname,
                    Surname = user.Surname,
                    Group = user.Group,
                    BirthDate = user.DateOfBirth,
                    Role = user.Role.ToString(),
                    PhotoPath = user.PathToFaceImage,
                    Date = DateTime.Now
                });
            }
            catch (TimeoutException ex)
            {
                newLog.Action = "Проход заблокирован";
                newLog.Description = "Время действия токена вышло";

                return StatusCode(422, new
                {
                    response = false,
                    detail = "Время действия токена вышло",
                    message = "Время, с того момента, когда токен был создан превысило 15 секунд",
                    userId = user.Id,
                    Name = user.Name,
                    Lastname = user.Lastname,
                    Surname = user.Surname,
                    Group = user.Group,
                    BirthDate = user.DateOfBirth,
                    Role = user.Role.ToString(),
                    PhotoPath = user.PathToFaceImage,
                    Date = DateTime.Now
                });
            }
            catch (NullReferenceException ex)
            {
                newLog.Action = "Проход заблокирован";
                newLog.Description = "Пользователь или кабинет не найден";

                return StatusCode(404, new
                {
                    response = false,
                    detail = "Пользователь или кабинет не найден",
                    message = "Пользователь или кабинет с айди, указанным в токене, не найден",
                    userId = user.Id,
                    Name = user.Name,
                    Lastname = user.Lastname,
                    Surname = user.Surname,
                    Group = user.Group,
                    BirthDate = user.DateOfBirth,
                    Role = user.Role.ToString(),
                    PhotoPath = user.PathToFaceImage,
                    Date = DateTime.Now
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                newLog.Action = "Поле Access пользователя == false";
                newLog.Description = "Пользователь не имеет доступа к проходу";

                return StatusCode(404, new
                {
                    response = false,
                    detail = "Поле Access пользователя == false",
                    message = "Пользователь не имеет доступа к проходу",
                    userId = user.Id,
                    Name = user.Name,
                    Lastname = user.Lastname,
                    Surname = user.Surname,
                    Group = user.Group,
                    BirthDate = user.DateOfBirth,
                    Role = user.Role.ToString(),
                    PhotoPath = user.PathToFaceImage,
                    Date = DateTime.Now
                });
            }
            catch (Exception ex)
            {
                newLog.Action = "Проход заблокирован";
                newLog.Description = $"{ex.Message}";

                return StatusCode(500, new
                {
                    response = false,
                    detail = "Пользователь не имеет доступа к кабинету",
                    message = $"{ex.Message}",
                    userId = user.Id,
                    Name = user.Name,
                    Lastname = user.Lastname,
                    Surname = user.Surname,
                    Group = user.Group,
                    BirthDate = user.DateOfBirth,
                    Role = user.Role.ToString(),
                    PhotoPath = user.PathToFaceImage,
                    Date = DateTime.Now
                });
            }
            finally
            {
                if (newLog.UserId > 0 && newLog.UserId!=null)
                {
                    _appDb.Logs.Add(newLog);
                    _appDb.SaveChanges();
                }
            }
        }
    }
}
