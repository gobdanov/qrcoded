using Microsoft.AspNetCore.Mvc;
using qrcoded.Classes;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace qrcoded.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DebugController : ControllerBase
    {
        [HttpGet]
        public IEnumerable<string> DebugMethod()
        {
            AppDbContext db = new AppDbContext();
            return new string[] {  };
        }
    }
}
