using FinanceAPI.Application.DTOs;
using FinanceAPI.WebAPI.ModelViews;


namespace FinanceAPI.Application.InterfacesServices
{
    public interface IUsersService
    {
        Task<string> CreateUserAsync(UsersModelView NewUser);
        Task<List<UsersDTO>> GetAllUsersAsync(string MyUsername);
        Task<UsersDTO> GetUserByIdAsync(string MyUsername, int UserId);
        Task<List<UsersDTO>> GetUsersByUsernameAsync(string MyUsername, string UsernameToFind);
        Task<string> UpdateUserAsync(string MyUsername, UsersUpdateDTO Users);
        Task<string> DeleteUserByUsernameAsync(string MyUsername, string UsernameToDelete);
        Task<string> DeleteMyUserAsync(string MyUsername, string Password);
        Task GetUserinfo(string MyUsername);
    }
}
