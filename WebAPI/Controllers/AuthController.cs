using FinanceAPI.Application.Services;
using FinanceAPI.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FinanceAPI.WebAPI.Controllers
{
    [ApiController]
    [Route("API/V1/Auth")]
    public class AuthController : Controller
    {
        private readonly IUsersRepository _UserRepository;
        private readonly TokenService _TokenService;

        public AuthController(IUsersRepository UserRepository, TokenService TokenService)
        {
            _UserRepository = UserRepository;
            _TokenService = TokenService;
        }

        [HttpPost]
        public async Task<IActionResult> Auth(string Username, string Password)
        {
            if (Username == null || Password == null)
            {
                return BadRequest("Prencha todos os campos corretamente!");
            }

            var MyUser = await _UserRepository.GetUserByUsernameAsync(Username);

            if (MyUser == null)
            {
                return BadRequest("Usuário ou senha incorretos!");
            }

            var Cripto = new CriptoPass();
            var CriptoPassword = Cripto.CriptoPassword(Password);

            if (MyUser.username == Username && MyUser.password == CriptoPassword)
            {
                var CreateToken = _TokenService.GenerateToken(MyUser);
                return Ok("Você foi autenticado com sucesso!\n Este é seu token: " + CreateToken);
            }

            return BadRequest("Usuário ou senha incorretos!");
        }
    }
}

