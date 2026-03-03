using LSC.PersonalNotes.Application.Dtos;
using LSC.PersonalNotes.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LSC.PersonalNotes.Application.Interfaces
{
    public interface INoteService
    {
        List<Note> GetNotesByUserId(int userId);
        Task<List<Note>> GetNotesByUserIdAsync(int userId);
        Task<List<Note>> GetNotesByCategoryIdAsync(int categoryId);
        Task<NoteDto> GetNoteByIdAsync(int noteId);
        Task AddNoteAsync(CreateNoteDto note);
        Task UpdateNoteAsync(Note note);
        Task DeleteNoteAsync(int noteId);
    }
}
