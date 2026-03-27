using Microsoft.EntityFrameworkCore;
using FinanceAPI.Domain.Model;
using FinanceAPI.Domain.Interfaces;
using FinanceAPI.Application.DTOs;
using FinanceAPI.WebAPI.ModelViews;
using FinanceAPI.Infra.DataContext;

namespace FinanceAPI.Infra.Repositories
{
    public class TransactionsRepository : ITransactionsRepository
    {
        private readonly ConnectionContext _Context;

        public TransactionsRepository(ConnectionContext Context)
        {
            _Context = Context;
        }

        public async Task CreateTransactionAsync(Transactions Transaction)
        {
            _Context.Transactions.Add(Transaction);
            _Context.SaveChangesAsync();
        }

        public async Task<List<TransactionsDTO>> GetAllTransactionsAsync(int UserId)
        {
            var AllTransactions = await _Context.Transactions.Select(t => new TransactionsDTO
            {
                TransactionId = t.transactionid,
                UserId = t.userid,
                CategoryId = t.categoryid,
                Description = t.description,
                Value = t.value,

            }).Where(u => u.UserId == UserId).ToListAsync();
            return AllTransactions;
        }

        public async Task<TransactionsDTO> GetTransactionByIdAsync(int UserId, int TransactionId)
        {
            var TransactionsById = await _Context.Transactions.Select(t => new TransactionsDTO
            {
                TransactionId = t.transactionid,
                UserId = t.userid,
                CategoryId = t.categoryid,
                Description = t.description,
                Value = t.value,

            }).Where(u => u.UserId == UserId && u.TransactionId == TransactionId).FirstOrDefaultAsync();
            return TransactionsById;
        }

        public async Task<List<TransactionsDTO>> GetTransactionsByDescriptionAsync(int UserId, string Description)
        {
            var TransactionsByDescription = await _Context.Transactions.Select(t => new TransactionsDTO
            {
                TransactionId = t.transactionid,
                UserId = t.userid,
                CategoryId = t.categoryid,
                Description = t.description,
                Value = t.value,

            }).Where(u => u.UserId == UserId && u.Description.Contains(Description)).ToListAsync();

            return TransactionsByDescription;
        }

        public async Task<List<TransactionsDTO>> GetTransactionsByCategoryAsync(int UserId, int CategoryId)
        {
            var TransactionsByCategory = await _Context.Transactions.Select(t => new TransactionsDTO
            {
                TransactionId = t.transactionid,
                UserId = t.userid,
                CategoryId = t.categoryid,
                Description = t.description,
                Value = t.value,

            }).Where(u => u.UserId == UserId && u.CategoryId == CategoryId).ToListAsync();

            return TransactionsByCategory;
        }

        public async Task<List<TransactionsDTO>> GetTransactionsByValueAsync(int UserId, float MinValue, float MaxValue)
        {
            var TransactionsByValue = await _Context.Transactions.Select(t => new TransactionsDTO
            {
                TransactionId = t.transactionid,
                UserId = t.userid,
                CategoryId = t.categoryid,
                Description = t.description,
                Value = t.value,

            }).Where(u => u.UserId == UserId && u.Value >= MinValue && u.Value <= MaxValue).ToListAsync();

            return TransactionsByValue;
        }

        public async Task UpdateTransactionAsync(int UserId, int TransactionId, TransactionsModelView Transaction)
        {
            var UpdatedTransaction = await _Context.Transactions.Where(t => t.transactionid == TransactionId && t.userid == UserId).FirstOrDefaultAsync();
            UpdatedTransaction.UpdateTransaction(Transaction.CategoryId, Transaction.Description, Transaction.Value);
            _Context.SaveChangesAsync();
        }

        public async Task DeleteTransactionAsync(int UserId, int TransactionId)
        {
            var DeletedTransaction = await _Context.Transactions.Where(t => t.transactionid == TransactionId && t.userid == UserId).FirstOrDefaultAsync();
            _Context.Transactions.Remove(DeletedTransaction);
            _Context.SaveChangesAsync();
        }
    }
}
