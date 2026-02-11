using LSC.PersonalNotes.Application.DTOs;
using LSC.PersonalNotes.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LSC.PersonalNotes.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    //[Authorize]
    public class NotesController : ControllerBase
    {
        private readonly INoteAppService _service;

        public NotesController(INoteAppService service)
        {
            _service = service;
        }

        [HttpGet("by-category/{categoryId}")]
        public async Task<IActionResult> GetNotesByCategory(int categoryId)
        {
            var userId = 1; // For demo: normally read from Entra ID Access Token
            var notes = await _service.GetNotesByCategoryAsync(categoryId, userId);
            return Ok(notes);
        }

        [HttpGet("by-user/{userId}")]
        public async Task<IActionResult> GetNotesByUser(int? userId)
        {
            userId = 1; // For demo: normally read from Entra ID Access Token
            await Task.Delay(2000);
            
            var notes = await _service.GetNotesByUserAsync(userId ?? 0);
            return Ok(notes);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetNoteById(int id)
        {
            var userId = 1; // For demo: normally read from Entra ID Access Token
            var note = await _service.GetNoteByIdAsync(id); // you may also query with userid filter, its just a demo to understand many different ways
            if (note == null && note?.UserId!=userId) return NotFound();

            return Ok(note);
        }

        [HttpPost]
        public async Task<IActionResult> CreateNote([FromBody] CreateNoteDto dto)
        {
            // For demo: normally read from Entra ID Access Token
            int userId = 1;

            var created = await _service.CreateNoteAsync(dto, userId);
            return CreatedAtAction(nameof(GetNoteById), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateNote(int id, UpdateNoteDto dto)
        {
            var success = await _service.UpdateNoteAsync(id, dto);
            if (!success) return NotFound();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteNote(int id)
        {
            var success = await _service.DeleteNoteAsync(id);
            if (!success) return NotFound();

            return NoContent();
        }
    }

}
