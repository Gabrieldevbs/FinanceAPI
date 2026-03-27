using System.ComponentModel.DataAnnotations;

namespace FinanceAPI.WebAPI.ModelViews
{
    public class CategoriesModelView
    {
        [Required]
        public string CategoryName { get; set; }
    }
}
