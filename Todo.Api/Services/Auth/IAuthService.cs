using Todo.Api.DTOs.Auth;

namespace Todo.Api.Services.Auth
{
    public interface IAuthService
    {
        public Task<UserAuthResponseDto> Register(RegisterDto dto);
    }
}
