using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using FinanceAPI.Application.DTOs;
using FinanceAPI.Application.InterfacesServices;
using FinanceAPI.WebAPI.ModelViews;

namespace FinanceAPI.WebAPI.Controllers
{
    [ApiController]
    [Route("API/V1/Users")]
    public class UsersController : ControllerBase
    {
        private readonly IUsersService _UsersService;

        public UsersController(IUsersService UsersService)
        {
            _UsersService = UsersService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateUserAsync([FromForm] UsersModelView NewUser)
        {
            var UserCreated = await _UsersService.CreateUserAsync(NewUser);
            return Ok("O usuário(a) " + NewUser.username + " foi criado com sucesso!");
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetAllUsersAsync()
        {
            var MyUsername = User.FindFirst("username")?.Value;
            var Users = await _UsersService.GetAllUsersAsync(MyUsername);
            return Ok(Users);
        }

        [Authorize]
        [HttpGet]
        [Route("{UserId:int}")]
        public async Task<IActionResult> GetUserByIdAsync(int UserId)
        {
            var Username = User.FindFirst("username")?.Value;
            var UserFound = await _UsersService.GetUserByIdAsync(Username, UserId);
            return Ok(UserFound);
        }

        [Authorize]
        [HttpGet]
        [Route("{UsernameToFind}")]
        public async Task<IActionResult> GetUsersByUsernameAsync(string UsernameToFind)
        {
            var Username = User.FindFirst("username")?.Value;
            var UsersFound = await _UsersService.GetUsersByUsernameAsync(Username, UsernameToFind);
            return Ok(UsersFound);
        }

        [Authorize]
        [HttpPut]
        public async Task<IActionResult> UpdateUserAsync([FromForm] UsersUpdateDTO Users)
        {
            var Username = User.FindFirst("username")?.Value;
            var UserUpdated = await _UsersService.UpdateUserAsync(Username, Users);
            return Ok(UserUpdated);
        }

        [Authorize]
        [HttpDelete]
        public async Task<IActionResult> DeleteUserByUsername(string UsernameToDelete)
        {
            var MyUsername = User.FindFirst("username")?.Value;
            var UserDeleted = await _UsersService.DeleteUserByUsernameAsync(MyUsername, UsernameToDelete);
            return Ok(UserDeleted);
        }

        [Authorize]
        [HttpDelete]
        [Route("MyUser")]
        public async Task<IActionResult> DeleteMyUserAsync(string Password)
        {
            var MyUsername = User.FindFirst("username")?.Value;
            var UserDeleted = await _UsersService.DeleteMyUserAsync(MyUsername, Password);
            return Ok(UserDeleted);

        }

        [Authorize]
        [HttpGet]
        [Route("MyUserinfo")]
        public async Task<IActionResult> GetUserinfo()
        {
            var MyUsername = User.FindFirst("username")?.Value;
            await _UsersService.GetUserinfo(MyUsername);
            var MyId = User.FindFirst("userid")?.Value;
            return Ok("Id: " + MyId + "\n" + "Username: " + MyUsername);
        }
    }
}
