using FinanceAPI.Application.DTOs;
using FinanceAPI.Application.InterfacesServices;
using FinanceAPI.Domain.Interfaces;
using FinanceAPI.Domain.Model;
using FinanceAPI.Application.Services;
using FinanceAPI.WebAPI.ModelViews;

namespace FinanceAPI.Application.Service
{
    public class UsersService : IUsersService
    {
        private readonly IUsersRepository _usersRepository;

        public UsersService(IUsersRepository UsersRepository)
        {
            _usersRepository = UsersRepository;
        }

        public async Task<string> CreateUserAsync(UsersModelView NewUser)
        {
            var Username = NewUser.username;
            var Password = NewUser.password;
            var UsernameExists = await _usersRepository.GetUserByUsernameAsync(Username);

            if (UsernameExists != null)
            {
                throw new ArgumentException("Já existe um usuário com este Username. Tente novamente com outro Username");
            }

            var Cripto = new CriptoPass();
            var CriptoPassword = Cripto.CriptoPassword(Password);

            await _usersRepository.CreateUserAsync(new Users(Username, CriptoPassword));

            return "Usuário(a) " + NewUser.username + " criado com sucesso!";
        }

        public async Task<List<UsersDTO>> GetAllUsersAsync(string MyUsername)
        {
            var MyUser = await _usersRepository.GetUserByUsernameAsync(MyUsername);

            if (MyUser == null)
            {
                throw new UnauthorizedAccessException("Você precisa deslogar e logar novamente para completar a operação!");
            }

            var Users = await _usersRepository.GetAllUsersAsync();

            if (Users.Count() == 0)
            {
                throw new KeyNotFoundException("Não há registros de usuários!");
            }

            return Users;
        }

        public async Task<UsersDTO> GetUserByIdAsync(string MyUsername, int UserId)
        {
            var MyUser = await _usersRepository.GetUserByUsernameAsync(MyUsername);

            if (MyUser == null)
            {
                throw new UnauthorizedAccessException("Você precisa deslogar e logar novamente para completar a operação!");
            }

            var UserFound = await _usersRepository.GetUserByIdAsync(UserId);

            if (UserFound == null)
            {
                throw new ArgumentException("Não existe usuário com esse Id");
            }

            return UserFound;
        }

        public async Task<List<UsersDTO>> GetUsersByUsernameAsync(string MyUsername, string UsernameToFind)
        {
            var MyUser = await _usersRepository.GetUserByUsernameAsync(MyUsername);

            if (MyUser == null)
            {
                throw new UnauthorizedAccessException("Você precisa deslogar e logar novamente para completar a operação!");
            }

            var UsersFound = await _usersRepository.GetUsersByUsernameAsync(UsernameToFind);

            if (UsersFound == null)
            {
                throw new KeyNotFoundException("Não existe usuário com esse Username");
            }

            if (UsersFound.Count == 0)
            {
                throw new KeyNotFoundException("Não existe registros de usuários com esse Username!");
            }

            return UsersFound;
        }

        public async Task<string> UpdateUserAsync(string MyUsername, UsersUpdateDTO Users)
        {
            var UserToUpdate = await _usersRepository.GetUserByUsernameAsync(MyUsername);

            if (UserToUpdate == null)
            {
                throw new KeyNotFoundException("O usuário não existe!");
            }

            var Password = Users.password;
            var Cripto = new CriptoPass();
            var CriptoPassword = Cripto.CriptoPassword(Password);
            var PasswordMatch = UserToUpdate.password;

            if (CriptoPassword != PasswordMatch)
            {
                throw new UnauthorizedAccessException("A senha não confere com a senha do usuário. Tente novamente!");
            }

            if (Users.username == null && Users.newpassword == null)
            {
                throw new ArgumentException("Não há alterações a serem feitas. Tente novamente com um novo Username ou uma nova senha!");
            }

            var NewPassword = Users.newpassword;
            var CriptoNewPassword = Cripto.CriptoPassword(NewPassword);

            var NewUser = new UsersUpdateDTO(
                Users.username ?? MyUsername,
                CriptoPassword,
                CriptoNewPassword ?? PasswordMatch);

            await _usersRepository.UpdateUserAsync(MyUsername, NewUser);

            return MyUsername + " foi atualizado com sucesso!";
        }

        public async Task<string> DeleteUserByUsernameAsync(string MyUsername, string UsernameToDelete)
        {
            var MyUser = await _usersRepository.GetUserByUsernameAsync(MyUsername);

            if (MyUser == null)
            {
                throw new UnauthorizedAccessException("Você precisa deslogar e logar novamente para completar a operação!");
            }

            var UserToDelete = await _usersRepository.GetUserByUsernameAsync(UsernameToDelete);

            if (UserToDelete == null)
            {
                throw new KeyNotFoundException("Este usuário não existe!");
            }

            await _usersRepository.DeleteUserByUsernameAsync(UsernameToDelete);

            return "O(a) usuário(a) " + UsernameToDelete + " foi deletado(a) com sucesso!";
        }

        public async Task<string> DeleteMyUserAsync(string MyUsername, string Password)
        {
            var MyUser = await _usersRepository.GetUserByUsernameAsync(MyUsername);

            if (MyUser == null)
            {
                throw new UnauthorizedAccessException("Você precisa deslogar e logar novamente para completar a operação!");
            }

            if (Password == null)
            {
                throw new ArgumentException("Digite a senha do usuário para confirmar a operação de exclusão da conta!");
            }

            var MyPassword = MyUser.password;
            var Cripto = new CriptoPass();
            var CriptoPassword = Cripto.CriptoPassword(Password);

            if (MyPassword != CriptoPassword)
            {
                throw new UnauthorizedAccessException("A senha não confere com a senha do usuário. Tente novamente!");
            }

            await _usersRepository.DeleteUserByUsernameAsync(MyUsername);

            return "O(a) usuário(a) " + MyUsername + " foi deletado(a) com sucesso!";
        }

        public async Task GetUserinfo(string MyUsername)
        {
            var MyUser = await _usersRepository.GetUserByUsernameAsync(MyUsername);

            if (MyUser == null)
            {
                throw new UnauthorizedAccessException("Você precisa deslogar e logar novamente para completar a operação!");
            }

        }
    }
}
