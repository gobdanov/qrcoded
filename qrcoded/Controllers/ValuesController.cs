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
            var cabinet = new common.Models.Object { Id = "А402" };
            var cabinet2 = new common.Models.Object { Id = "А403" };
            var dermitory_entry = new common.Models.Object { Id = "Общежитие_вход" };
            var dermitory_exit = new common.Models.Object { Id = "Общежитие_выход" };
            var tech_entry = new common.Models.Object { Id = "Тех_главный_вход" };
            var tech_exit = new common.Models.Object { Id = "Тех_главный_выход" };
            db.Objects.Add(cabinet);
            db.Objects.Add(cabinet2);
            db.Objects.Add(cabinet);
            db.Objects.Add(dermitory_entry);
            db.Objects.Add(dermitory_exit);
            db.Objects.Add(tech_entry);
            db.Objects.Add(tech_exit);

            // 2. Создаём пользователей
            var user = new Users
            {
                Email = "gobdanov@inbox.ru",
                PasswordHash = "TKlVySLsv8+HiIZaVsih3M5ANYPrQOxaBJU35xfSNGg=",
                SystemRole = Users.SystemRoleEnum.Scanner
            };

            var user1 = new Users
            {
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

            var user2 = new Users
            {
                Name = "Яна",
                Surname = "Белослудцева",
                Lastname = "Сергеевна",
                DateOfBirth = new DateTime(2007, 4, 9),
                Group = "ИСП-23-1",
                Email = "nblsldcv@gmail.com",
                PasswordHash = "TKlVySLsv8+HiIZaVsih3M5ANYPrQOxaBJU35xfSNGg=",
                HaveAccess = true,
                Role = Users.RoleEnum.Student,
                SystemRole = Users.SystemRoleEnum.User,
                PathToFaceImage = "/images/faces/belosludtseva_face.jpg"
            };

            var user3 = new Users
            {
                Name = "Александр",
                Surname = "Ощепков",
                Lastname = "Олегович",
                DateOfBirth = new DateTime(1998, 02, 11),
                Email = "nblsldcv@gmail.com",
                PasswordHash = "TKlVySLsv8+HiIZaVsih3M5ANYPrQOxaBJU35xfSNGg=",
                HaveAccess = true,
                Role = Users.RoleEnum.Teacher,
                SystemRole = Users.SystemRoleEnum.Admin,
                PathToFaceImage = "/images/faces/oshepkov_face.jpg"
            };

            db.Users.Add(user);
            db.Users.Add(user2);
            db.Users.Add(user3);

            // Сохраняем, чтобы получить Id (если он не задан явно)
            db.SaveChanges();

            // 3. Даём доступ пользователю яна к кабинету А402, к теху входу и к теху выходу
            var accessYanaToA402 = new AccessToCabinet
            {
                IdUser = user2.Id,
                IdCabinet = cabinet.Id
            };

            var accessYanaToTechEntry = new AccessToCabinet
            {
                IdUser = user2.Id,
                IdCabinet = tech_entry.Id
            };

            var accessYanaToTechExit = new AccessToCabinet
            {
                IdUser = user2.Id,
                IdCabinet = tech_exit.Id
            };
            db.AccessToCabinet.Add(accessYanaToA402);
            db.AccessToCabinet.Add(accessYanaToTechEntry);
            db.AccessToCabinet.Add(accessYanaToTechExit);

            db.SaveChanges();
        }
    }
}
