using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using Todo.Api.DTOs.Categories;
using Todo.Api.Services.Categories;

namespace Todo.Api.Controllers.Categories
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoriesService _categoriesService;

        public CategoriesController(ICategoriesService categoriesService)
        {
            _categoriesService = categoriesService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCategories()
        {
            var categories = await _categoriesService.GetAllCategories();
            return Ok(categories);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] SaveCategoryDto dto)
        {
            var category = await _categoriesService.Create(dto);
            return StatusCode(StatusCodes.Status201Created, category);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] SaveCategoryDto dto)
        {
            if (!await _categoriesService.Update(id, dto))
                return NotFound();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                if (!await _categoriesService.Delete(id))
                    return NotFound();

                return NoContent();
            }
            catch (MySqlException ex) when (ex.Number == 1451)
            {
                return Conflict("Category is used by tasks");
            }
        }
    }
}
