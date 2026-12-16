using common.Models;
using Microsoft.AspNetCore.Mvc;
using qrcoded.Classes;

namespace qrcoded.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ObjectsController : ControllerBase
    {
        private AppDbContext _appDb = new AppDbContext();

        /// <summary>
        /// Получение всех объектов, к которым применяется система контроля пропусков
        /// </summary>
        /// <returns>Список объектов</returns>
        /// <response code="200">Список объектов успешно получен.</response>
        /// <response code="500">Ошибка сервера</response>
        [HttpGet]
        [Route("GetObjects")]
        public ActionResult GetLogs()
        {
            try
            {
                List<common.Models.Object> listObjects = _appDb.Objects.ToList();
                return Ok(listObjects);
            }
            catch (Exception ex)
            {
                return Problem(detail: $"{ex.Message}", statusCode: 500);
            }
        }
    }
}
