using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinanceAPI.Domain.Model
{
    [Table("transactions")]
    public class Transactions
    {
        [Key]
        public int transactionid { get; private set; }
        public int userid { get; private set; }
        public int categoryid { get; private set; }
        public string description { get; private set; }
        public float value { get; private set; }

        public Transactions() { }

        public Transactions(int UserId, int CategoryId, string Description, float Value)
        {
            this.userid = UserId;
            this.categoryid = CategoryId;
            this.description = Description;
            this.value = Value;
        }

        public void UpdateTransaction(int CategoryId, string Description, float Value)
        {
            this.categoryid = CategoryId;
            this.description = Description;
            this.value = Value;
        }
    }
}
