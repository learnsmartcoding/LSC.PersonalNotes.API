using LSC.PersonalNotes.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LSC.PersonalNotes.Application.Interfaces
{
    public interface INoteRepository
    {
        List<Note> GetNotesByUserId(int userId);
        Task<List<Note>> GetNotesByUserIdAsync(int userId);
        Task<List<Note>> GetNotesByCategoryIdAsync(int categoryId);
        Task<Note?> GetNoteByIdAsync(int noteId);
        Task AddNoteAsync(Note note);
        Task UpdateNoteAsync(Note note);
        Task DeleteNoteAsync(int noteId);
    }
}
