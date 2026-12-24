using common.Models;
using Microsoft.AspNetCore.Mvc;
using qrcoded.Classes;

namespace qrcoded.Controllers
{
    /// <summary>
    /// Управление доступом пользователей к кабинетам.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class AccessToCabinetController : ControllerBase
    {
        private readonly AppDbContext _appDb;

        /// <summary>
        /// Создаёт контроллер с контекстом базы данных для текущего запроса.
        /// </summary>
        /// <param name="appDb">Контекст базы данных приложения.</param>
        public AccessToCabinetController(AppDbContext appDb)
        {
            _appDb = appDb;
        }

        /// <summary>
        /// Выдаёт пользователю доступ к существующему кабинету.
        /// </summary>
        [HttpPost("linkUserToCabinet/{userId:int}/{cabinetId}")]
        public ActionResult LinkUserToCabinet(int userId, string cabinetId)
        {
            if (userId <= 0)
            {
                return BadRequest(new { detail = "ID пользователя должен быть положительным числом" });
            }

            if (string.IsNullOrWhiteSpace(cabinetId))
            {
                return BadRequest(new { detail = "ID кабинета не может быть пустым" });
            }

            cabinetId = cabinetId.Trim();

            try
            {
                var userExists = _appDb.Users.Any(user => user.Id == userId);
                if (!userExists)
                {
                    return NotFound(new { detail = "Пользователь с указанным ID не найден" });
                }

                var cabinetExists = _appDb.Objects.Any(cabinet => cabinet.Id == cabinetId);
                if (!cabinetExists)
                {
                    return NotFound(new { detail = "Кабинет с указанным ID не найден" });
                }

                var accessExists = _appDb.AccessToCabinet.Any(access =>
                    access.IdUser == userId && access.IdCabinet == cabinetId);
                if (accessExists)
                {
                    return Conflict(new { detail = "У пользователя уже есть доступ к этому кабинету" });
                }

                _appDb.AccessToCabinet.Add(new AccessToCabinet
                {
                    IdUser = userId,
                    IdCabinet = cabinetId
                });

                _appDb.SaveChanges();

                return Ok(new
                {
                    detail = "Доступ к кабинету выдан",
                    userId,
                    cabinetId
                });
            }
            catch (Exception ex)
            {
                return Problem(detail: ex.Message, statusCode: 500);
            }
        }

        /// <summary>
        /// Возвращает ID кабинетов, к которым у пользователя есть доступ.
        /// </summary>
        [HttpGet("getCabinetsForUser/{userId:int}")]
        public ActionResult<List<string>> GetCabinetsForUser(int userId)
        {
            try
            {
                var userExists = _appDb.Users.Any(user => user.Id == userId);
                if (!userExists)
                {
                    return NotFound(new { detail = "Пользователь с указанным ID не найден" });
                }

                var cabinetIds = _appDb.AccessToCabinet
                    .Where(access => access.IdUser == userId)
                    .Select(access => access.IdCabinet)
                    .Distinct()
                    .OrderBy(cabinetId => cabinetId)
                    .ToList();

                return Ok(cabinetIds);
            }
            catch (Exception ex)
            {
                return Problem(detail: ex.Message, statusCode: 500);
            }
        }

        /// <summary>
        /// Возвращает пользователей и кабинеты, к которым у них есть доступ.
        /// </summary>
        [HttpGet("getAllUsersWithAccess")]
        public ActionResult GetAllUsersWithAccess()
        {
            try
            {
                var accessEntries = _appDb.AccessToCabinet
                    .Join(
                        _appDb.Users,
                        access => access.IdUser,
                        user => user.Id,
                        (access, user) => new
                        {
                            access.IdCabinet,
                            user.Surname,
                            user.Name,
                            user.Lastname
                        })
                    .ToList();

                var result = accessEntries
                    .Select(entry => new
                    {
                        UserFullName = string.Join(" ", new[]
                        {
                            entry.Surname,
                            entry.Name,
                            entry.Lastname
                        }.Where(name => !string.IsNullOrWhiteSpace(name))),
                        CabinetId = entry.IdCabinet
                    })
                    .ToList();

                return Ok(result);
            }
            catch (Exception ex)
            {
                return Problem(detail: ex.Message, statusCode: 500);
            }
        }
    }
}
