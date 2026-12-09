using Todo.Api.DTOs.Auth;

namespace Todo.Api.Repository.User
{
    using Todo.Api.DTOs.Users;

    public interface IUserRepository
    {
        Task<Entities.User?> Create(CreateUserDto userDto);
        Task<Entities.User?> GetByEmail(string email);
        Task<Entities.User?> GetById(int id);
        Task<string?> GetRoleById(int id);
        Task<List<UserListItemDto>> GetAll();
    }
}
