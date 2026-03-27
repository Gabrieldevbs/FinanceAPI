using System.ComponentModel.DataAnnotations;

namespace FinanceAPI.WebAPI.ModelViews
{
    public class TransactionsModelView
    {
        [Required]
        public int CategoryId { get; set; }
        [Required]
        public string Description { get; set; }
        [Required]
        public float Value { get; set; }

        public TransactionsModelView() { }

        public TransactionsModelView(int CategoryId, string Description, float Value)
        {
            this.CategoryId = CategoryId;
            this.Description = Description;
            this.Value = Value;
        }
    }
}
