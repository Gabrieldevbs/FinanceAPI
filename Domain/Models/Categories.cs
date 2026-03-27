using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace FinanceAPI.Domain.Model
{
    [Table("categories")]
    public class Categories
    {
        [Key]
        public int categoryid { get; private set; }
        public string categoryname { get; private set; }


        public Categories() { }

        public Categories(string CategoryName)
        {
            categoryname = CategoryName;
        }

        public void UpdateCategoryName(string NewCategoryName)
        {
            categoryname = NewCategoryName;
        }
    }
}
