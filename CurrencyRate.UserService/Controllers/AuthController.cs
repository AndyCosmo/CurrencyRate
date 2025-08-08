using CurrencyRate.Shared.Requests;
using CurrencyRate.Shared.Responses;
using CurrencyRate.UserService.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CurrencyRate.UserService.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<ActionResult<UserLoginResponse>> Login([FromBody] UserLoginRequest request, CancellationToken ct = default)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var response = await _authService.Login(request, ct);

                return Ok(response);
            }
            catch (OperationCanceledException)
            {
                return StatusCode(499, "Запрос отменен");
            }
        }

        [Authorize]
        [HttpPost("logout")]
        [Authorize]
        public async Task<IActionResult> Logout([FromBody] string refreshToken, CancellationToken ct = default)
        {
            try
            {
                await _authService.Logout(refreshToken, ct);

                return NoContent();
            }
            catch (OperationCanceledException)
            {
                return StatusCode(499, "Запрос отменен");
            }
        }

        [AllowAnonymous]
        [HttpPost("refresh-token")]
        public async Task<ActionResult<UserLoginRequest>> RefreshToken([FromBody] string refreshToken, CancellationToken ct = default)
        {
            try
            {
                var response = await _authService.RefreshToken(refreshToken, ct);

                return Ok(response);
            }
            catch (OperationCanceledException)
            {
                return StatusCode(499, "Запрос отменен");
            }
        }
    }
}
