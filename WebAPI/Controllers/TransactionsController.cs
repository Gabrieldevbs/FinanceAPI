using FinanceAPI.Application.DTOs;
using FinanceAPI.Application.InterfacesServices;
using FinanceAPI.WebAPI.ModelViews;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinanceAPI.WebAPI.Controllers
{
    [ApiController]
    [Route("API/V1/Transactions")]
    [Authorize]
    public class TransactionsController : ControllerBase
    {
        private readonly ITransactionsService _TransactionsService;
        public TransactionsController(ITransactionsService TransactionsService)
        {
            _TransactionsService = TransactionsService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateTransactionAsync([FromForm]TransactionsModelView Transaction)
        {
            var MyUsername = User.FindFirst("username")?.Value;
            var UserCreated = await _TransactionsService.CreateTransactionAsync(MyUsername, Transaction);
            return Ok(UserCreated);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllTransactionsAsync()
        {
            var MyUsername = User.FindFirst("username")?.Value;
            var Transactions = await _TransactionsService.GetAllTransactionsAsync(MyUsername);
            return Ok(Transactions);
        }

        [HttpGet]
        [Route("TransactionId")]
        public async Task<IActionResult> GetTransactionByIdAsync(int TransactionId)
        {
            var MyUsername = User.FindFirst("username")?.Value;
            var TransactionById = await _TransactionsService.GetTransactionByIdAsync(MyUsername, TransactionId);
            return Ok(TransactionById);

        }

        [HttpGet]
        [Route("Description")]
        public async Task<IActionResult> GetTransactionsByDescriptionAsync(string Description)
        {
            var MyUsername = User.FindFirst("username")?.Value;
            var TransactionsByDescription = await _TransactionsService.GetTransactionsByDescriptionAsync(MyUsername, Description);
            return Ok(TransactionsByDescription);
        }

        [HttpGet]
        [Route("CategoryName")]
        public async Task<IActionResult> GetTransactionsByCategory(string CategoryName)
        {
            var MyUsername = User.FindFirst("username")?.Value;
            var TransactionsByCategory = await _TransactionsService.GetTransactionsByCategory(MyUsername, CategoryName);
            return Ok(TransactionsByCategory);
        }

        [HttpGet]
        [Route("Value")]
        public async Task<IActionResult> GetTransactionsByValueAsync(float MinValue, float MaxValue)
        {
            var MyUsername = User.FindFirst("username")?.Value;
            var TransactionsByValue = await _TransactionsService.GetTransactionsByValueAsync(MyUsername, MinValue, MaxValue);
            return Ok(TransactionsByValue);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateTransactionAsync([FromForm] TransactionUpdateDTO Transaction)
        {
            var MyUsername = User.FindFirst("username")?.Value;
            var UpdatedTransaction = await _TransactionsService.UpdateTransactionAsync(MyUsername, Transaction);
            return Ok(UpdatedTransaction);
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteTransactionAsync(int TransactionId)
        {
            var MyUsername = User.FindFirst("username")?.Value;
            var DeletedTransaction = await _TransactionsService.DeleteTransactionAsync(MyUsername, TransactionId);
            return Ok(DeletedTransaction);
        }

    }
}
