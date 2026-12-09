using Todo.Api.DTOs.Categories;
using Category = Todo.Api.Entities.Category;

namespace Todo.Api.Services.Categories
{
    public interface ICategoriesService
    {
        Task<List<Category>> GetAllCategories();
        Task<Category> Create(SaveCategoryDto dto);
        Task<bool> Update(int id, SaveCategoryDto dto);
        Task<bool> Delete(int id);
    }
}
