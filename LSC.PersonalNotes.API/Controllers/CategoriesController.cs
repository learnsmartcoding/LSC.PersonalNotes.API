using LSC.PersonalNotes.Application.DTOs;
using LSC.PersonalNotes.Application.Interfaces;
using LSC.PersonalNotes.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LSC.PersonalNotes.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriesController : ControllerBase
    {
        private readonly INoteAppService _service;
        private readonly IUserClaims userClaims;

        public CategoriesController(INoteAppService service, IUserClaims userClaims )
        {
            _service = service;
            this.userClaims = userClaims;
        }

        [HttpGet]
        public async Task<IActionResult> GetCategories()
        {
            int mockUserId = await userClaims.GetUserUserIdAsync();
            var categories = await _service.GetCategoriesByUserAsync(mockUserId);
            if (!categories.Any())
            {
                var itemsToAdd = new List<string>() {  "Learning", "Youtube", "work" };
                foreach (var item in itemsToAdd)
                {
                    var dto = new CreateCategoryDto() { Name = item };
                    //add default categories // seed for each users
                    _service.CreateCategoryAsync(dto, mockUserId).Wait();
                }
                categories = await _service.GetCategoriesByUserAsync(mockUserId);

            }
            return Ok(categories);
        }

        [HttpGet("{categoryId}/byuserid")]
        public async Task<IActionResult> GetCategoryByUserAsync(int categoryId)
        {
            // For demo: normally read userId from Azure Entra token
            int mockUserId = await userClaims.GetUserUserIdAsync();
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
        [Authorize]
        public async Task<IActionResult> CreateCategory([FromBody] CreateCategoryDto dto)
        {
            // For demo: normally read userId from Azure Entra token
            int mockUserId = userClaims.GetUserInfo().UserId;

            var created = await _service.CreateCategoryAsync(dto, mockUserId);
            return CreatedAtAction(nameof(GetCategoryById), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> UpdateCategory(int id, [FromBody] UpdateCategoryDto dto)
        {
            var success = await _service.UpdateCategoryAsync(id, dto);
            if (!success) return NotFound();
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var success = await _service.DeleteCategoryAsync(id);
            if (!success) return NotFound();
            return NoContent();
        }
    }

}
