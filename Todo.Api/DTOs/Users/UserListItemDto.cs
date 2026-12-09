using Todo.Api.DTOs.Auth;

namespace Todo.Api.DTOs.Users
{
    public class UserListItemDto : UserResponseDto
    {
        public string Role { get; set; } = string.Empty;
    }
}
