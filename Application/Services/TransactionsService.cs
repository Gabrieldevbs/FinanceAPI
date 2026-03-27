using FinanceAPI.Application.DTOs;
using FinanceAPI.Application.InterfacesServices;
using FinanceAPI.Domain.Interfaces;
using FinanceAPI.WebAPI.ModelViews;
using FinanceAPI.Domain.Model;

namespace FinanceAPI.Application.Service
{
    public class TransactionsService : ITransactionsService
    {
        private readonly ITransactionsRepository _TransactionsRepository;
        private readonly ICategoriesRepository _CategoriesRepository;
        private readonly IUsersRepository _UsersRepository;

        public TransactionsService(ITransactionsRepository TransactionsRepository, ICategoriesRepository CategoriesRepository, IUsersRepository UsersRepository)
        {
            _TransactionsRepository = TransactionsRepository;
            _CategoriesRepository = CategoriesRepository;
            _UsersRepository = UsersRepository;

        }

        public async Task<string> CreateTransactionAsync(string MyUsername, TransactionsModelView Transaction)
        {
            var MyUser = await _UsersRepository.GetUserByUsernameAsync(MyUsername);

            if (MyUser == null)
            {
                throw new UnauthorizedAccessException("Você precisa deslogar e logar novamente para completar a operação!");
            }

            var CategoryId = Transaction.CategoryId;
            var Categories = await _CategoriesRepository.GetCategoryByIdAsync(CategoryId);

            if (Categories == null)
            {
                throw new KeyNotFoundException("Essa categoria não existe!");
            }

            var NewTransaction = new Transactions(MyUser.userid, CategoryId, Transaction.Description, Transaction.Value);

            await _TransactionsRepository.CreateTransactionAsync(NewTransaction);

            return "A transação " + Transaction.Description + " foi criado(a) com sucesso!";
        }

        public async Task<List<TransactionsDTO>> GetAllTransactionsAsync(string MyUsername)
        {
            var MyUser = await _UsersRepository.GetUserByUsernameAsync(MyUsername);

            if (MyUser == null)
            {
                throw new UnauthorizedAccessException("Você precisa deslogar e logar novamente para completar a operação!");
            }

            var UserId = MyUser.userid;
            var Transactions = await _TransactionsRepository.GetAllTransactionsAsync(UserId);

            if (Transactions.Count == 0)
            {
                throw new KeyNotFoundException("Não existe registros de transação");
            }

            return Transactions;
        }

        public async Task<TransactionsDTO> GetTransactionByIdAsync(string MyUsername, int TransactionId)
        {
            var MyUser = await _UsersRepository.GetUserByUsernameAsync(MyUsername);

            if (MyUser == null)
            {
                throw new UnauthorizedAccessException("Você precisa deslogar e logar novamente para completar a operação!");
            }

            var UserId = MyUser.userid;
            var TransactionById = await _TransactionsRepository.GetTransactionByIdAsync(UserId, TransactionId);

            if (TransactionById == null)
            {
                throw new KeyNotFoundException("Não existe transação com esse Id!");
            }

            return TransactionById;

        }

        public async Task<List<TransactionsDTO>> GetTransactionsByDescriptionAsync(string MyUsername, string Description)
        {
            var MyUser = await _UsersRepository.GetUserByUsernameAsync(MyUsername);

            if (MyUser == null)
            {
                throw new UnauthorizedAccessException("Você precisa deslogar e logar novamente para completar a operação!");
            }

            var UserId = MyUser.userid;
            var TransactionsByDescription = await _TransactionsRepository.GetTransactionsByDescriptionAsync(UserId, Description);

            if (TransactionsByDescription == null)
            {
                throw new KeyNotFoundException("Não existe transação com esse nome!");
            }

            if (TransactionsByDescription.Count == 0)
            {
                throw new KeyNotFoundException("Não existe registros de transação com esse nome!");
            }

            return TransactionsByDescription;
        }

        public async Task<List<TransactionsDTO>> GetTransactionsByCategory(string MyUsername, string CategoryName)
        {
            var MyUser = await _UsersRepository.GetUserByUsernameAsync(MyUsername);

            if (MyUser == null)
            {
                throw new UnauthorizedAccessException("Você precisa deslogar e logar novamente para completar a operação!");
            }

            var UserId = MyUser.userid;
            var Category = await _CategoriesRepository.GetCategoryByNameAsync(CategoryName);

            if (Category == null)
            {
                throw new KeyNotFoundException("Essa categoria não existe!");
            }

            var CategoryId = Category.CategoryId;
            var TransactionsByCategory = await _TransactionsRepository.GetTransactionsByCategoryAsync(UserId, CategoryId);

            if (TransactionsByCategory.Count == 0)
            {
                throw new KeyNotFoundException("Não existe registros de transação com essa categoria!");
            }

            return TransactionsByCategory;
        }

        public async Task<List<TransactionsDTO>> GetTransactionsByValueAsync(string MyUsername, float MinValue, float MaxValue)
        {
            var MyUser = await _UsersRepository.GetUserByUsernameAsync(MyUsername);

            if (MyUser == null)
            {
                throw new UnauthorizedAccessException("Você precisa deslogar e logar novamente para completar a operação!");
            }
            var UserId = MyUser.userid;

            if (MinValue < 0 || MaxValue < 0)
            {
                throw new ArgumentException("Os valores não podem ser menores que zero");
            }

            if (MinValue >= MaxValue)
            {
                throw new ArgumentException("O valor máximo deve ser maior que o valor mínimo");
            }

            var TransactionsByValue = await _TransactionsRepository.GetTransactionsByValueAsync(UserId, MinValue, MaxValue);

            if (TransactionsByValue.Count == 0)
            {
                throw new KeyNotFoundException("Não existe registros de transação com esses valores!");
            }

            return TransactionsByValue;
        }

        public async Task<string> UpdateTransactionAsync(string MyUsername, TransactionUpdateDTO Transaction)
        {
            var MyUser = await _UsersRepository.GetUserByUsernameAsync(MyUsername);

            if (MyUser == null)
            {
                throw new UnauthorizedAccessException("Você precisa deslogar e logar novamente para completar a operação!");
            }

            var UserId = MyUser.userid;
            var TransactionToUpdate = await _TransactionsRepository.GetTransactionByIdAsync(UserId, Transaction.TransactionId);

            if (TransactionToUpdate == null)
            {
                throw new KeyNotFoundException("Não existe transação com esse Id!");
            }

            if (Transaction.CategoryId == TransactionToUpdate.CategoryId && Transaction.Description == TransactionToUpdate.Description
                && Transaction.Value == TransactionToUpdate.Value)
            {
                throw new ArgumentException("Não há nada para mudar!");
            }

            if (Transaction.CategoryId != null)
            {
                var Category = await _CategoriesRepository.GetCategoryByIdAsync((int)Transaction.CategoryId);

                if (Category == null)
                {
                    throw new KeyNotFoundException("Essa categoria não é válida.");
                }
            }

            var UpdatedTransaction = new TransactionsModelView(
                Transaction.CategoryId ?? TransactionToUpdate.CategoryId,
                Transaction.Description ?? TransactionToUpdate.Description,
                Transaction.Value ?? TransactionToUpdate.Value
            );

            await _TransactionsRepository.UpdateTransactionAsync(UserId, Transaction.TransactionId, UpdatedTransaction);

            if (Transaction.Description == null)
            {
                return "A categoria " + TransactionToUpdate.Description + " foi atualizada com sucesso!";
            }

            return "A categoria " + Transaction.Description + " foi atualizada com sucesso!";
        }

        public async Task<string> DeleteTransactionAsync(string MyUsername, int TransactionId)
        {
            var MyUser = await _UsersRepository.GetUserByUsernameAsync(MyUsername);

            if (MyUser == null)
            {
                throw new UnauthorizedAccessException("Você precisa deslogar e logar novamente para completar a operação!");
            }

            var UserId = MyUser.userid;
            var TransactionToDelete = await _TransactionsRepository.GetTransactionByIdAsync(UserId, TransactionId);

            if (TransactionToDelete == null)
            {
                throw new KeyNotFoundException("Não existe transação com esse Id!");
            }

            await _TransactionsRepository.DeleteTransactionAsync(UserId, TransactionId);

            return "A categoria " + TransactionToDelete.Description + " foi deletada com sucesso!";
        }
    }
}
