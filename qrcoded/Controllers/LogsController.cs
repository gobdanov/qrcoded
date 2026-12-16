using common.Models;
using Microsoft.AspNetCore.Mvc;
using qrcoded.Classes;

namespace qrcoded.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LogsController : ControllerBase
    {
        private AppDbContext _appDb = new AppDbContext();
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
