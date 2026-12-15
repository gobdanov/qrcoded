using System.Net;
using System.Net.Mail;

namespace qrcoded.Classes
{
    public class Mail
    {
        public static void SendMessage(string Message, string to)
        {
            var smtpClient = new SmtpClient("smtp.yandex.ru")
            {
                Port = 587,
                Credentials = new NetworkCredential("gobdanov@yandex.ru", "pyoodiyzlemlpoqs"),
                EnableSsl = true
            };

            smtpClient.Send("gobdanov@yandex.ru", to, "проект RegIn", Message);
        }
    }
}
