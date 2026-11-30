namespace Todo.Api.Services.Jwt
{
    public interface IJwtService
    {
        string GenerateToken(int userId, string email);  
    }
}
