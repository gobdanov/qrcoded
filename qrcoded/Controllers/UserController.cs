using Microsoft.AspNetCore.Mvc;
using qrcoded.Classes;

namespace qrcoded.Controllers
{
    public class UserController : ControllerBase
    {
        public AppDbContext _appDb = new AppDbContext();
        [HttpGet]
        public ActionResult DebugMethod()
        {
            _appDb.Fi

        }
    }
}
