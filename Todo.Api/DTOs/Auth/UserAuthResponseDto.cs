namespace Todo.Api.DTOs.Auth
{
    public class UserAuthResponseDto
    {
        public UserResponseDto User { get; set; } = null!;
        public string AccessToken { get; set; } = null!;
        public string TokenType { get; set; } = "Bearer";
    }
}
