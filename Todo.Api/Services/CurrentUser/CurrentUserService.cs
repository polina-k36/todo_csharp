using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Todo.Api.Services.CurrentUser;

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(
        IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public int UserId
    {
        get
        {
            var user = _httpContextAccessor.HttpContext?.User;

            if (user?.Identity?.IsAuthenticated != true)
            {
                throw new UnauthorizedAccessException(
                    "User is not authenticated"
                );
            }

            var userIdClaim = user.FindFirst(
                JwtRegisteredClaimNames.Sub
            );

            if (userIdClaim == null ||
                !int.TryParse(userIdClaim.Value, out int userId))
            {
                throw new UnauthorizedAccessException(
                    "Invalid user ID claim"
                );
            }

            return userId;
        }
    }
}