using FinanceAPI.Domain.Model;
using FinanceAPI.Application.DTOs;

namespace FinanceAPI.Domain.Interfaces
{
    public interface IUsersRepository
    {
        Task CreateUserAsync(Users User);
        Task<List<UsersDTO>> GetAllUsersAsync();
        Task<UsersDTO> GetUserByIdAsync(int UserId);
        Task<List<UsersDTO>> GetUsersByUsernameAsync(string Username);
        Task<Users> GetUserByUsernameAsync(string Username);
        Task UpdateUserAsync(string Username, UsersUpdateDTO User);
        Task DeleteUserByUsernameAsync(string Username);
    }
}
