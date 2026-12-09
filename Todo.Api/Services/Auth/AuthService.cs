using System.IdentityModel.Tokens.Jwt;
using System.Security.Cryptography;
using System.Text;
using Todo.Api.DTOs.Auth;
using Todo.Api.Repository.Session;
using Todo.Api.Repository.User;
using Todo.Api.Services.Jwt;
using Session = Todo.Api.Entities.Session;
using User = Todo.Api.Entities.User;

namespace Todo.Api.Services.Auth
{
    public class AuthService: IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IJwtService _jwtService;
        private readonly SessionRepository _sessionRepository;

        public AuthService(
            IUserRepository userRepository,
            IJwtService jwtService,
            SessionRepository sessionRepository,
            IHttpContextAccessor httpContextAccessor)
        {
            _userRepository = userRepository;
            _jwtService = jwtService;
            _sessionRepository = sessionRepository;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<UserAuthResponseDto?> Register(RegisterDto dto)
        {
            var existingUser = await _userRepository.GetByEmail(dto.Email);

            if (existingUser != null)
                return null;

            string passwordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);

            var user = new CreateUserDto
            {
                Name = dto.Name,
                Email = dto.Email,
                PasswordHash = passwordHash,
            };

            var createdUser = await _userRepository.Create(user);

            if (createdUser == null)
                throw new InvalidOperationException("User was not created");

            return await CreateSession(createdUser);
        }

        public async Task<UserAuthResponseDto?> Login(LoginDto dto)
        {
            var existingUser = await _userRepository.GetByEmail(dto.Email);

            if (existingUser == null)
                return null;

            bool isPasswordValid = BCrypt.Net.BCrypt.Verify(
                dto.Password,
                existingUser.PasswordHash
            );

            if (!isPasswordValid)
                return null;

            return await CreateSession(existingUser);
        }

        public async Task<UserAuthResponseDto?> Refresh(RefreshTokenDto dto)
        {
            string newRefreshToken = GenerateRefreshToken();
            var user = await _sessionRepository.Rotate(
                HashToken(dto.RefreshToken),
                HashToken(newRefreshToken)
            );

            if (user == null)
                return null;

            return CreateResponse(user, newRefreshToken);
        }

        public int? GetCurrentUserId()
        {
            var user = _httpContextAccessor.HttpContext?.User;
            if (user?.Identity?.IsAuthenticated != true)
                return null;

            var claim = user.FindFirst(JwtRegisteredClaimNames.Sub);
            if (!int.TryParse(claim?.Value, out int userId) || userId <= 0)
                return null;
            return userId;
        }
        public async Task<UserResponseDto?> GetProfile()
        {
            int? userId = GetCurrentUserId();
            if (userId == null)
                return null;
            var user = await _userRepository.GetById(userId.Value);
            if (user == null)
                return null;
            return new UserResponseDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email
            };
        }

        public async Task Logout(RefreshTokenDto dto)
        {
            await _sessionRepository.Delete(HashToken(dto.RefreshToken));
        }

        private async Task<UserAuthResponseDto> CreateSession(User user)
        {
            string refreshToken = GenerateRefreshToken();
            var response = CreateResponse(user, refreshToken);
            var now = DateTime.UtcNow;

            await _sessionRepository.Create(new Session
            {
                UserId = user.Id,
                TokenHash = HashToken(refreshToken),
                CreatedAt = now,
                ExpiresAt = now.AddDays(30)
            });

            return response;
        }

        private UserAuthResponseDto CreateResponse(User user, string refreshToken)
        {
            return new UserAuthResponseDto
            {
                User = new UserResponseDto
                {
                    Id = user.Id,
                    Name = user.Name,
                    Email = user.Email
                },
                AccessToken = _jwtService.GenerateToken(user.Id, user.Email)
            };
        }

        private static string GenerateRefreshToken()
        {
            return Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
        }

        private static string HashToken(string token)
        {
            return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
        }
    }
}
