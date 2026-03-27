using System.ComponentModel.DataAnnotations;

namespace FinanceAPI.Application.DTOs
{
    public class TransactionsDTO
    {
        public int TransactionId { get; set; }
        [Required]
        public int CategoryId { get; set; }
        public int UserId { get; set;}
        [Required]
        public string Description { get; set; }
        [Required]
        public float Value { get; set; }
    }
}
