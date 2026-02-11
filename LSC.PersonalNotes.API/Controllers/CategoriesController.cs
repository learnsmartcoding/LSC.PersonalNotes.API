using LSC.PersonalNotes.Application.DTOs;
using LSC.PersonalNotes.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LSC.PersonalNotes.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriesController : ControllerBase
    {
        private readonly INoteAppService _service;

        public CategoriesController(INoteAppService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetCategories()
        {
            var categories = await _service.GetCategoriesAsync();
            return Ok(categories);
        }

        [HttpGet("{categoryId}/byuserid")]
        public async Task<IActionResult> GetCategoryByUserAsync(int categoryId)
        {
            // For demo: normally read userId from Azure Entra token
            int mockUserId = 1;
            var categories = await _service.GetCategoryByIdAsync(categoryId);
            return Ok(categories);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCategoryById(int id)
        {
            var category = await _service.GetCategoryByIdAsync(id);
            if (category == null) return NotFound();

            return Ok(category);
        }

        [HttpPost]
        //[Authorize]
        public async Task<IActionResult> CreateCategory([FromBody] CreateCategoryDto dto)
        {
            // For demo: normally read userId from Azure Entra token
            int mockUserId = 1;

            var created = await _service.CreateCategoryAsync(dto, mockUserId);
            return CreatedAtAction(nameof(GetCategoryById), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        //[Authorize]
        public async Task<IActionResult> UpdateCategory(int id, [FromBody] UpdateCategoryDto dto)
        {
            var success = await _service.UpdateCategoryAsync(id, dto);
            if (!success) return NotFound();
            return NoContent();
        }

        [HttpDelete("{id}")]
        //[Authorize]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var success = await _service.DeleteCategoryAsync(id);
            if (!success) return NotFound();
            return NoContent();
        }
    }

}
