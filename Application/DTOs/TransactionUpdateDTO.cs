using System.ComponentModel.DataAnnotations;

namespace FinanceAPI.Application.DTOs
{
    public class TransactionUpdateDTO
    {
        [Required]
        public int TransactionId { get; set; }

        public int? CategoryId { get; set; }

        public string? Description { get; set; }

        public float? Value { get; set; }
    }
}
