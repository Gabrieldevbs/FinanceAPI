using Microsoft.EntityFrameworkCore;
using FinanceAPI.Domain.Model;
using FinanceAPI.Domain.Interfaces;
using FinanceAPI.Application.DTOs;
using FinanceAPI.Infra.DataContext;

namespace FinanceAPI.Infra.Repositories
{
    public class CategoriesRepository : ICategoriesRepository
    {
        private readonly ConnectionContext _Context;

        public CategoriesRepository(ConnectionContext Context)
        {
            _Context = Context;
        }

        public async Task CreateCategoryAsync(Categories Category)
        {
            _Context.Categories.Add(Category);
            _Context.SaveChangesAsync();

        }

        public async Task<List<CategoriesDTO>> GetAllCategoriesAsync()
        {
            return await _Context.Categories.Select(c => new CategoriesDTO
            {
                CategoryId = c.categoryid,
                CategoryName = c.categoryname

            }).ToListAsync();
        }

        public async Task<CategoriesDTO> GetCategoryByNameAsync(string CategoryName)
        {
            return await _Context.Categories.Select(c => new CategoriesDTO
            {
                CategoryId = c.categoryid,
                CategoryName = c.categoryname

            }).Where(c => c.CategoryName == CategoryName).FirstOrDefaultAsync();
        }

        public async Task<CategoriesDTO> GetCategoryByIdAsync(int CategoryId)
        {
            return await _Context.Categories.Select(c => new CategoriesDTO
            {
                CategoryId = c.categoryid,
                CategoryName = c.categoryname

            }).Where(c => c.CategoryId == CategoryId).FirstOrDefaultAsync();
        }

        public async Task UpdateCategoryAsync(CategoriesDTO Category)
        {
            var CategoryToUpdate = await _Context.Categories.Where(c => c.categoryid == Category.CategoryId).FirstOrDefaultAsync();     
            CategoryToUpdate.UpdateCategoryName(Category.CategoryName);
            await _Context.SaveChangesAsync();

        }

        public async Task DeleteCategoryAsync(string CategoryName)
        {
            var CategoryToDelete = await _Context.Categories.Where(c => c.categoryname == CategoryName).FirstOrDefaultAsync();
            _Context.Categories.Remove(CategoryToDelete);
            await _Context.SaveChangesAsync();

        }
    }
}

