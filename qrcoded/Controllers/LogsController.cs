using common.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using qrcoded.Classes;

namespace qrcoded.Controllers
{
    /// <summary>
    /// Контроллер для получения журналов событий (логов) проходов и действий в системе.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class LogsController : ControllerBase
    {
        private AppDbContext _appDb = new AppDbContext();
        /// <summary>
        /// Получение полного списка записей из журнала событий (логов).
        /// </summary>
        /// <returns>Список объектов <see cref="Log"/>.</returns>
        /// <response code="200">Список логов успешно получен.</response>
        /// <response code="500">Внутренняя ошибка сервера при обращении к базе данных.</response>
        [HttpGet]
        [Route("GetLogs")]
        public ActionResult GetLogs()
        {
            try
            {
                List<Log> listLog = _appDb.Logs.ToList();
                return Ok(listLog);
            }
            catch(Exception ex)
            {
                return Problem(detail: $"{ex.Message}", statusCode: 500);
            }
        }
    }
}


