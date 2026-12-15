using common.Models;
using Microsoft.AspNetCore.Mvc;
using qrcoded.Classes;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace qrcoded.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class DebugController : ControllerBase
    {
        static AppDbContext db = new AppDbContext();
        [HttpGet]
        public IEnumerable<string> DebugMethod()
        {
            AppDbContext db = new AppDbContext();
            CreateDefaultValues();
            return new string[] {  };
        }

        public static void CreateDefaultValues()
        {
            // 1. Создаём кабинет А402
            var cabinet = new Cabinet { Id = "А402" };
            db.Cabinet.Add(cabinet);

            // 2. Создаём пользователя
            var user = new Users
            {
                Id = 1,
                Name = "Вадим",
                Surname = "Богданов",
                Lastname = "Александрович",
                DateOfBirth = new DateTime(2007, 5, 1),
                Group = "ИСП-23-1",
                Email = "gobdanov@inbox.ru",
                PasswordHash = "TKlVySLsv8+HiIZaVsih3M5ANYPrQOxaBJU35xfSNGg=",
                HaveAccess = true,
                Role = Users.RoleEnum.Student,
                SystemRole = Users.SystemRoleEnum.Scanner,
                IsDermitoryResident = true,
                InDermitory = true,
                PathToFaceImage = "/images/faces/bogdanov_face.jpg"
            };
            db.Users.Add(user);

            // Сохраняем, чтобы получить Id (если он не задан явно)
            db.SaveChanges();

            // 3. Даём доступ пользователю к кабинету А402
            var access = new AccessToCabinet
            {
                IdUser = user.Id,
                IdCabinet = cabinet.Id
            };
            db.AccessToCabinet.Add(access);

            db.SaveChanges();
        }
    }
}
