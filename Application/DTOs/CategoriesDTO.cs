using System.ComponentModel.DataAnnotations;

namespace FinanceAPI.Application.DTOs
{
    public class CategoriesDTO
    {
        [Required]
        public int CategoryId { get; set; }
        [Required]
        public string CategoryName { get; set; }

        public CategoriesDTO(){ }

        public CategoriesDTO(string CategoryName)
        {
            this.CategoryName = CategoryName;        }
    }
}
