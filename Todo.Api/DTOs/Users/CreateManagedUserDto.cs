using System.ComponentModel.DataAnnotations;
using Todo.Api.DTOs.Auth;

namespace Todo.Api.DTOs.Users
{
    public class CreateManagedUserDto : RegisterDto
    {
        [Required]
        [RegularExpression("^(user|admin)$")]
        public string Role { get; set; } = "user";
    }
}
