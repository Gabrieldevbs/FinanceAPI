using FinanceAPI.Application.DTOs;
using FinanceAPI.Application.InterfacesServices;
using FinanceAPI.WebAPI.ModelViews;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinanceAPI.WebAPI.Controllers
{
    [ApiController]
    [Route("API/V1/Categories")]
    [Authorize]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoriesService _categoriesService;

        public CategoriesController(ICategoriesService CategoriesService)
        {
            _categoriesService = CategoriesService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateCategoryAsync([FromForm] CategoriesModelView Category)
        {
            var MyUsername = User.FindFirst("username")?.Value;
            var UserCreated = await _categoriesService.CreateCategoryAsync(MyUsername, Category);
            return Ok(UserCreated);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCategoriesAsync()
        {
            var MyUsername = User.FindFirst("username")?.Value;
            var Categories = await _categoriesService.GetAllCategoriesAsync(MyUsername);
            return Ok(Categories);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateCategoryAsync([FromForm] CategoriesDTO Category)
        {
            var MyUsername = User.FindFirst("username")?.Value;
            var UpdatedCategory = await _categoriesService.UpdateCategoryAsync(MyUsername, Category);
            return Ok(UpdatedCategory);

        }

        [HttpDelete]
        public async Task<IActionResult> DeleteCategoryAsync(string CategoryName)
        {
            var MyUsername = User.FindFirst("username")?.Value;
            var DeletedCategory = await _categoriesService.DeleteCategoryAsync(MyUsername, CategoryName);
            return Ok(DeletedCategory);

        }

    }
}
