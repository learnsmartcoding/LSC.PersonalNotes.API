using AutoMapper;
using LSC.PersonalNotes.Application.Dtos;
using LSC.PersonalNotes.Application.Interfaces;
using LSC.PersonalNotes.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace LSC.PersonalNotes.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NoteController : ControllerBase
    {
        private readonly INoteService noteService;
        private readonly IMapper mapper;

        public NoteController(INoteService noteService, IMapper mapper)
        {
            this.noteService = noteService;
            this.mapper = mapper;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var data = await noteService.GetNoteByIdAsync(id);
            if (data == null || data.Id == 0)
                return NotFound();

            return Ok(data);
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetByUser(int userId)
        {
            var data = await noteService.GetNotesByUserIdAsync(userId);
            var result = mapper.Map<List<NoteDto>>(data);
            return Ok(result);
        }

        [HttpGet("category/{categoryId}")]
        public async Task<IActionResult> GetByCategory(int categoryId)
        {
            var data = await noteService.GetNotesByCategoryIdAsync(categoryId);
            var result = mapper.Map<List<NoteDto>>(data);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] CreateNoteDto note)
        {
            await noteService.AddNoteAsync(note);
            return CreatedAtAction(nameof(Get), new { id = 0 }, null);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] UpdateNoteDto note)
        {
            if (id != note.Id) return BadRequest();

            var existing = await noteService.GetNoteByIdAsync(id);
            if (existing == null || existing.Id == 0) return NotFound();

            var toUpdate = mapper.Map<Note>(note);
            toUpdate.UserId = existing.UserId;
            toUpdate.CreatedOn = existing.CreatedOn;

            await noteService.UpdateNoteAsync(toUpdate);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existing = await noteService.GetNoteByIdAsync(id);
            if (existing == null || existing.Id == 0) return NotFound();

            await noteService.DeleteNoteAsync(id);
            return NoContent();
        }
    }
}
