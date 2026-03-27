using System.ComponentModel.DataAnnotations;

namespace FinanceAPI.Application.DTOs
{
    public class UsersUpdateDTO
    {
        public string? username { get; set; }
        [Required]
        public string password { get; set; }
        public string? newpassword { get; set; }

        public UsersUpdateDTO() { }

        public UsersUpdateDTO(string Username, string Password, string NewPassword)
        {
            username = Username;
            password = Password;
            newpassword = NewPassword;
        }

    }
}
