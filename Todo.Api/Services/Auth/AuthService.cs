using Org.BouncyCastle.Crypto.Generators;
using Todo.Api.DTOs.Auth;
using Todo.Api.Entities;
using Todo.Api.Repository.User;
using Todo.Api.Services.Jwt;

namespace Todo.Api.Services.Auth
{
    public class AuthService: IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IJwtService _jwtService;

        public AuthService(
            IUserRepository userRepository,
            IJwtService jwtService)
        {
            _userRepository = userRepository;
            _jwtService = jwtService;
        }

        public async Task<UserAuthResponseDto> Register(RegisterDto dto)
        {
            var existingUser = await _userRepository.GetByEmail(dto.Email);

            if (existingUser != null)
                throw new InvalidOperationException("User with this email already exists");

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

            string accessToken = this._jwtService.GenerateToken(createdUser.Id, createdUser.Email);


            return new UserAuthResponseDto
            {
                User = new UserResponseDto
                {
                    Id = createdUser.Id,
                    Name = createdUser.Name,
                    Email = createdUser.Email
                },
                AccessToken = accessToken
            };
        }
    }
}
