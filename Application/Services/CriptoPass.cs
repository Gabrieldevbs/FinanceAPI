using System.Security.Cryptography;
using System.Text;

namespace FinanceAPI.Application.Services
{
    public class CriptoPass
    {
        private string Cripto(MD5 Md5hash, string Password)
        {
            byte[] InputBytes = Md5hash.ComputeHash(System.Text.Encoding.UTF8.GetBytes(Password));
            StringBuilder Sb = new StringBuilder();
            for (int i = 0; i < InputBytes.Length; i++)
            {
                Sb.Append(InputBytes[0].ToString("X2"));
            }
            return Sb.ToString();
        }

        public string CriptoPassword(string Password)
        {
            if (Password == null)
            {
                return null;
            }

            using (MD5 Md5hash = MD5.Create())
            {
                return Cripto(Md5hash, Password);
            }
        }
    }
}
