using FinanceAPI.Application.DTOs;
using FinanceAPI.Application.InterfacesServices;
using FinanceAPI.Domain.Interfaces;
using FinanceAPI.WebAPI.ModelViews;
using FinanceAPI.Domain.Model;


namespace FinanceAPI.Application.Service
{
    public class CategoriesService : ICategoriesService
    {
        private readonly ICategoriesRepository _CategoriesRepository;
        private readonly IUsersRepository _UsersRepository;


        public CategoriesService(ICategoriesRepository CategoriesRepository, IUsersRepository UsersRepository)
        {
            _CategoriesRepository = CategoriesRepository;
            _UsersRepository = UsersRepository;
        }

        public async Task<string> CreateCategoryAsync(string MyUsername, CategoriesModelView Category)
        {
            var MyUser = await _UsersRepository.GetUserByUsernameAsync(MyUsername);

            if (MyUser == null)
            {
                throw new UnauthorizedAccessException("Você precisa deslogar e logar novamente para completar a operação!");
            }
            
            if (Category.CategoryName == null)
            {
                throw new ArgumentException("O nome da categoria não pode ser nulo");
            }

            var CategoryExists = await _CategoriesRepository.GetCategoryByNameAsync(Category.CategoryName);

            if (CategoryExists != null)
            {
                throw new ArgumentException("Essa Categoria já existe.");
            }

            var NewCategory = new Categories(Category.CategoryName);
            await _CategoriesRepository.CreateCategoryAsync(NewCategory);

            return "A categoria " + Category.CategoryName + " foi criada com sucesso!";
        }

        public async Task<List<CategoriesDTO>> GetAllCategoriesAsync(string MyUsername)
        {
            var MyUser = await _UsersRepository.GetUserByUsernameAsync(MyUsername);

            if (MyUser == null)
            {
                throw new UnauthorizedAccessException("Você precisa deslogar e logar novamente para completar a operação!");
            }

            var Categories = await _CategoriesRepository.GetAllCategoriesAsync();

            if (Categories.Count == 0)
            {
                throw new KeyNotFoundException("Não existe registros de Categorias!");
            }

            return Categories;
        }

        public async Task<string> UpdateCategoryAsync(string MyUsername, CategoriesDTO Category)
        {
            var MyUser = await _UsersRepository.GetUserByUsernameAsync(MyUsername);

            if (MyUser == null)
            {
                throw new UnauthorizedAccessException("Você precisa deslogar e logar novamente para completar a operação!");
            }

            var CategoryExistsById = await _CategoriesRepository.GetCategoryByIdAsync(Category.CategoryId);
            var CategoryExistsByName = await _CategoriesRepository.GetCategoryByNameAsync(Category.CategoryName);

            if (CategoryExistsById == null)
            {
                throw new KeyNotFoundException("Essa categoria não existe, escolha um Id válido.");
            }

            if (Category.CategoryName == CategoryExistsById.CategoryName)
            {
                throw new ArgumentException("O nome da categoria é o mesmo, escolha outro nome!");
            }

            if (CategoryExistsByName != null)
            {
                throw new ArgumentException("Essa categoria já existe, escolha outro nome.");
            }

            await _CategoriesRepository.UpdateCategoryAsync(Category);

            return "A categoria " + CategoryExistsById.CategoryName + " foi atualizada com sucesso para o nome " + Category.CategoryName;

        }

        public async Task<string> DeleteCategoryAsync(string MyUsername, string CategoryName)
        {
            var MyUser = await _UsersRepository.GetUserByUsernameAsync(MyUsername);

            if (MyUser == null)
            {
                throw new UnauthorizedAccessException("Você precisa deslogar e logar novamente para completar a operação!");
            }

            var CategoryToDelete = await _CategoriesRepository.GetCategoryByNameAsync(CategoryName);

            if (CategoryToDelete == null)
            {
                throw new KeyNotFoundException("A categoria não existe");
            }

            await _CategoriesRepository.DeleteCategoryAsync(CategoryName);

            return "A categoria " + CategoryName + " foi deletada com sucesso!";

        }
    }
}

