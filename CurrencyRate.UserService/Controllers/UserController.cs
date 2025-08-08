using CurrencyRate.Shared.Requests;
using CurrencyRate.Shared.Responses;
using CurrencyRate.UserService.Services;
using CurrencyRate.UserService.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CurrencyRate.UserService.Controllers
{
    [ApiController]
    [Route("api/user")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly ILogger<UserController> _logger;

        public UserController(IUserService userService, ILogger<UserController> logger)
        {
            _userService = userService;
            _logger = logger;
        }

        /// <summary>
        /// Зарегистрировать нового пользователя
        /// </summary>
        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<ActionResult<UserRegisterResponse>> RegisterUser([FromBody] UserRegisterRequest userRegisterRequest,
            CancellationToken ct = default)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var registerResponse = await _userService.RegisterUser(userRegisterRequest, ct);

                return CreatedAtAction(nameof(RegisterUser), registerResponse);
            }
            catch (ArgumentException ex)
            {
                _logger.LogError(ex, $"Ошибка введенных данных: {ex.Message}");

                return StatusCode(500, $"Ошибка введенных данных: {ex.Message}");
            }
            catch (OperationCanceledException)
            {
                return StatusCode(499, "Запрос отменен");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Ошибка регистрации пользователя: {ex.Message}");

                return StatusCode(500, $"Ошибка регистрации пользователя: {ex.Message}");
            }
        }
    }
}
