using FinanceAPI.Application.DTOs;
using FinanceAPI.WebAPI.ModelViews;

namespace FinanceAPI.Application.InterfacesServices
{
    public interface ITransactionsService
    {
        Task<string> CreateTransactionAsync(string MyUsername, TransactionsModelView Transaction);
        Task<List<TransactionsDTO>> GetAllTransactionsAsync(string MyUsername);
        Task<TransactionsDTO> GetTransactionByIdAsync(string MyUsername, int TransactionId);
        Task<List<TransactionsDTO>> GetTransactionsByDescriptionAsync(string MyUsername, string Description);
        Task<List<TransactionsDTO>> GetTransactionsByCategory(string MyUsername, string CategoryName);
        Task<List<TransactionsDTO>> GetTransactionsByValueAsync(string MyUsername, float MinValue, float MaxValue);
        Task<string> UpdateTransactionAsync(string MyUsername, TransactionUpdateDTO Transaction);
        Task<string> DeleteTransactionAsync(string MyUsername, int TransactionId);
        
    }
}
