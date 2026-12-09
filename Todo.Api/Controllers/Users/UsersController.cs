using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using Todo.Api.DTOs.Auth;
using Todo.Api.DTOs.Users;
using Todo.Api.Repository.User;
using Todo.Api.Services.Auth;

namespace Todo.Api.Controllers.Users
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUserRepository _userRepository;
        private readonly IAuthService _authService;

        public UsersController(IUserRepository userRepository, IAuthService authService)
        {
            _userRepository = userRepository;
            _authService = authService;
        }

        [HttpGet]
        public async Task<IActionResult> GetUsers()
        {
            int? userId = _authService.GetCurrentUserId();
            if (userId == null)
                return Unauthorized();

            var role = await _userRepository.GetRoleById(userId.Value);
            if (role != "admin" && role != "superadmin")
                return Forbid();

            var users = await _userRepository.GetAll();
            return Ok(users);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateManagedUserDto dto)
        {
            int? userId = _authService.GetCurrentUserId();
            if (userId == null)
                return Unauthorized();

            var role = await _userRepository.GetRoleById(userId.Value);
            if (role != "superadmin")
                return Forbid();

            if (await _userRepository.GetByEmail(dto.Email) != null)
                return Conflict("User with this email already exists");

            var newUser = new CreateUserDto
            {
                Name = dto.Name,
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                Role = dto.Role
            };

            try
            {
                var user = await _userRepository.Create(newUser)
                    ?? throw new InvalidOperationException("User was not created");

                return StatusCode(StatusCodes.Status201Created, new UserListItemDto
                {
                    Id = user.Id,
                    Name = user.Name,
                    Email = user.Email,
                    Role = newUser.Role
                });
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                return Conflict("User with this email already exists");
            }
        }
    }
}
