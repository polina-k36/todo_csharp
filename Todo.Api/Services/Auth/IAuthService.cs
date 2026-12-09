using Todo.Api.DTOs.Auth;


namespace Todo.Api.Services.Auth
{
    public interface IAuthService
    {
        public Task<UserAuthResponseDto?> Register(RegisterDto dto);
        public Task<UserAuthResponseDto?> Login(LoginDto dto);
        public Task<UserAuthResponseDto?> Refresh(RefreshTokenDto dto);
        public int? GetCurrentUserId();
        public Task<UserResponseDto?> GetProfile();
        public Task Logout(RefreshTokenDto dto);
    }
}
