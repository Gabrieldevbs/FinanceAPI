using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using FinanceAPI.Domain.Model;
using FinanceAPI.Domain.Interfaces;
using FinanceAPI.Application.DTOs;
using FinanceAPI.Infra.DataContext;

namespace FinanceAPI.Infra.Repositories
{
    public class UsersRepository : IUsersRepository
    {
        private readonly ConnectionContext _Context;

        public UsersRepository(ConnectionContext Context)
        {
            _Context = Context;
        }

        public async Task CreateUserAsync(Users User)
        {
            _Context.Users.Add(User);
            _Context.SaveChangesAsync();
        }

        public async Task<List<UsersDTO>> GetAllUsersAsync()
        {
            return await _Context.Users.Select(u => new UsersDTO { 
                UserId = u.userid, Username = u.username
            }).ToListAsync();
        }

        public async Task<UsersDTO> GetUserByIdAsync(int UserId)
        {
            return await _Context.Users.Select(u => new UsersDTO { 
                UserId = u.userid, Username = u.username
            }).Where(u => u.UserId == UserId).FirstOrDefaultAsync();
        }

        public async Task<List<UsersDTO>> GetUsersByUsernameAsync(string Username)
        {
            return await _Context.Users.Select(u => new UsersDTO { 
                UserId = u.userid, Username = u.username
            }).Where(u => u.Username.Contains(Username)).ToListAsync();
        }

        public async Task<Users> GetUserByUsernameAsync(string Username) {
            return await _Context.Users.Where(u => u.username == Username).FirstOrDefaultAsync();
        }

        public async Task UpdateUserAsync(string MyUsername, UsersUpdateDTO User)
        {
            var MyUser = await _Context.Users.Where(u => u.username == MyUsername).FirstOrDefaultAsync();
            MyUser.UpdateUser(User.username, User.newpassword);
            await _Context.SaveChangesAsync();
        }

        public async Task DeleteUserByUsernameAsync(string Username)
        {
            var UserToDelete = await _Context.Users.Where(u => u.username == Username).FirstOrDefaultAsync();
            _Context.Users.Remove(UserToDelete);
            await _Context.SaveChangesAsync();
        }
    }
}
