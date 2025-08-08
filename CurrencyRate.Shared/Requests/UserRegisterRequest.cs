using System.ComponentModel.DataAnnotations;

namespace CurrencyRate.Shared.Requests
{
    public class UserRegisterRequest
    {
        /// <summary>
        /// Имя пользователя
        /// </summary>
        [MinLength(4)]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Пароль
        /// </summary>
        [MinLength(6)]
        public string Password { get; set; } = string.Empty;
    }
}
