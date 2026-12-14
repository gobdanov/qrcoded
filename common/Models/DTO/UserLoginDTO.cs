using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace common.Models.DTO
{
    public class UserLoginDTO
    {
        /// <summary>
        /// электронная почта авторизируемого пользователя
        /// </summary>
        /// <example>gobdanov@inbox.ru</example>
        public string Email { get; set; }
        /// <summary>
        /// пароль авторизируемого пользователя
        /// </summary>
        /// <example>pass123</example>
        public string Password { get; set; }
    }
}
