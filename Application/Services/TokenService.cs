using Microsoft.Extensions.Options;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.IdentityModel.Tokens.Jwt;
using FinanceAPI.Domain.Model;
using FinanceAPI.WebAPI.Configs;

namespace FinanceAPI.Application.Services
{
    public class TokenService
    {
        private readonly KeyOptions _keyOptions;

        public TokenService(IOptions<KeyOptions> keyoptions)
        {
            _keyOptions = keyoptions.Value;
        }
        public object GenerateToken(Users User)
        {
            Console.WriteLine("ts: " + _keyOptions.Key);
            var Key = Encoding.ASCII.GetBytes(_keyOptions.Key);
            var TokenConfig = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new Claim[]
                {
                    new Claim("username", User.username),
                    new Claim("userid", User.userid.ToString()),
                }),
                Expires = DateTime.UtcNow.AddHours(2),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(Key), SecurityAlgorithms.HmacSha256Signature)

            };

            var TokenHandler = new JwtSecurityTokenHandler();
            var Token = TokenHandler.CreateToken(TokenConfig);
            var TokenString = TokenHandler.WriteToken(Token);
            return new
            {
                token = TokenString,
            };
        }
    }
}
