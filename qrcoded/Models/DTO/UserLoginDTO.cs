namespace qrcoded.Models.DTO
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
