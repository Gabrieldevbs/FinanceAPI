using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace FinanceAPI.Domain.Model
{
    [Table("users")]
    public class Users
    {
        [Key]
        public int userid { get; private set; }
        public string username { get; private set; }
        public string password { get; private set; }

        public Users() { }

        public Users(string Username, string Password)
        {
            this.username = Username;
            this.password = Password;
        }

        public void UpdateUser(string Username, string Password)
        {
            this.username = Username;
            this.password = Password;
        }
    }
}
