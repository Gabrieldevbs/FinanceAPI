using FinanceAPI.Application.DTOs;
using FinanceAPI.Domain.Model;

namespace FinanceAPI.Domain.Interfaces
{
    public interface ICategoriesRepository
    {
        Task CreateCategoryAsync(Categories Category);
        Task<List<CategoriesDTO>> GetAllCategoriesAsync();
        Task<CategoriesDTO> GetCategoryByNameAsync(string CategoryName);

        Task<CategoriesDTO> GetCategoryByIdAsync(int CategoryId);
        Task UpdateCategoryAsync(CategoriesDTO Category);
        Task DeleteCategoryAsync(string CategoryName);

    }
}
