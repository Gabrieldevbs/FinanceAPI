using FinanceAPI.Domain.Model;
using FinanceAPI.Application.DTOs;
using FinanceAPI.WebAPI.ModelViews;

namespace FinanceAPI.Domain.Interfaces
{
    public interface ITransactionsRepository
    {
        Task CreateTransactionAsync(Transactions Transaction);
        Task<List<TransactionsDTO>> GetAllTransactionsAsync(int UserId);
        Task<TransactionsDTO> GetTransactionByIdAsync(int UserId, int TransactionId);
        Task<List<TransactionsDTO>> GetTransactionsByDescriptionAsync(int UserId, string Description);
        Task<List<TransactionsDTO>> GetTransactionsByCategoryAsync(int UserId, int CategoryId);
        Task<List<TransactionsDTO>> GetTransactionsByValueAsync(int UserId, float MinValue, float MaxValue);
        Task UpdateTransactionAsync(int UserId, int CategoryId, TransactionsModelView ransaction);
        Task DeleteTransactionAsync(int UserId, int TransactionId);
    }
}
