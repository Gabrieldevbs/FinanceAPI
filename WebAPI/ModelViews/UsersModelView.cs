using System.ComponentModel.DataAnnotations;

namespace FinanceAPI.WebAPI.ModelViews
{
    public class UsersModelView
    {
        [Required]
        public string username { get; set; }
        [Required]
        public string password { get; set; }
    }
}
