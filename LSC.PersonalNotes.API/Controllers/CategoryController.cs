using LSC.PersonalNotes.Application.Dtos;
using LSC.PersonalNotes.Application.Interfaces;
using LSC.PersonalNotes.Domain.Entities;
using System.Linq;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LSC.PersonalNotes.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService categoryService;

        public CategoryController(ICategoryService categoryService)
        {
            this.categoryService = categoryService;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var data = await categoryService.GetCategoryByIdAsync(id);

            if (data == null || data.Id==0)
            {
                return NotFound();//404
            }

            return Ok(data);//200

        }


        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetByUser(int userId)
        {
            var data = await categoryService.GetCategoriesByUserIdAsync(userId);

            var result = data?.Select(c => new CategoryDto
            {
                Id = c.Id,
                Name = c.Name,
                UserId = c.UserId,
                CreatedOn = c.CreatedOn
            }).ToList();

            return Ok(result);
        }


        [HttpPost]
        public async Task<IActionResult> Post([FromBody] CreateCategoryDto category)
        {
            await categoryService.AddCategoryAsync(category);
            return Created();
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] UpdateCategoryDto category)
        {
            if (id != category.Id)
            {
                return BadRequest();
            }

            var existing = await categoryService.GetCategoryByIdAsync(id);
            if (existing == null || existing.Id == 0)
            {
                return NotFound();
            }

            var toupdate = new Category
            {
                Id = category.Id,
                Name = category.Name,
                UserId = existing.UserId,
                CreatedOn = existing.CreatedOn
            };

            await categoryService.UpdateCategoryAsync(toupdate);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existing = await categoryService.GetCategoryByIdAsync(id);
            if (existing == null || existing.Id == 0)
            {
                return NotFound();
            }

            await categoryService.DeleteCategoryAsync(id);
            return NoContent();
        }
    }
}
