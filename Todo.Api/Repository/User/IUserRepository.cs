using Todo.Api.DTOs.Auth;

namespace Todo.Api.Repository.User
{
    public interface IUserRepository
    {
        Task<Entities.User?> Create(CreateUserDto userDto);
        Task<Entities.User?> GetByEmail(string email);
    }
}
