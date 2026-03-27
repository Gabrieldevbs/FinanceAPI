using FinanceAPI.Application.DTOs;
using FinanceAPI.WebAPI.ModelViews;

namespace FinanceAPI.Application.InterfacesServices
{
    public interface ICategoriesService
    {
        Task<string> CreateCategoryAsync(string MyUsername, CategoriesModelView Category);
        Task<List<CategoriesDTO>> GetAllCategoriesAsync(string MyUsername);
        Task<string> UpdateCategoryAsync(string MyUsername, CategoriesDTO Category);
        Task<string> DeleteCategoryAsync(string MyUsername, string CategoryName);

    }
}
