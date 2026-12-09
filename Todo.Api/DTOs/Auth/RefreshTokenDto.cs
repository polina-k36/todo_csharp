using System.ComponentModel.DataAnnotations;

namespace Todo.Api.DTOs.Auth
{
    public class RefreshTokenDto
    {
        [Required]
        [StringLength(64, MinimumLength = 64)]
        public string RefreshToken { get; set; } = string.Empty;
    }
}