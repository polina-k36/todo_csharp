using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Todo.Api.DTOs.Auth;
using Todo.Api.Services.Auth;

namespace Todo.Api.Controllers.Auth
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("registration")]
        [AllowAnonymous]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            var res = await _authService.Register(dto);
            if (res == null)
                return Conflict("User with this email already exists");

            return StatusCode(StatusCodes.Status201Created, res);
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var res = await _authService.Login(dto);
            if (res == null)
                return Unauthorized("Password or email not valid");

            return Ok(res);
        }

        [HttpPost("refresh")]
        [AllowAnonymous]
        public async Task<IActionResult> Refresh([FromBody] RefreshTokenDto dto)
        {
            var res = await _authService.Refresh(dto);

            if (res == null)
                return Unauthorized("Refresh token not valid");

            return Ok(res);
        }

        [HttpGet("profile")]
        [Authorize]
        public async Task<IActionResult> GetProfile()
        {

            var res = await _authService.GetProfile();

            if (res == null)
                return Unauthorized("User not authorized");

            return Ok(res);
        }

        [HttpPost("logout")]
        [AllowAnonymous]
        public async Task<IActionResult> Logout([FromBody] RefreshTokenDto dto)
        {
            await _authService.Logout(dto);
            return NoContent();
        }
    }
}
