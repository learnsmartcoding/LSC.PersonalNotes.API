using LSC.PersonalNotes.Application.Dtos;
using LSC.PersonalNotes.Application.Interfaces;
using LSC.PersonalNotes.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LSC.PersonalNotes.Application.Services
{
    public class NoteService : INoteService
    {
        private readonly INoteRepository noteRepository;

        public NoteService(INoteRepository noteRepository)
        {
            this.noteRepository = noteRepository;
        }

        public Task AddNoteAsync(CreateNoteDto note)
        {
            var n = new Note
            {
                Title = note.Title,
                Content = note.Content,
                CategoryId = note.CategoryId,
                UserId = note.UserId
            };
            return noteRepository.AddNoteAsync(n);
        }

        public Task DeleteNoteAsync(int noteId)
        {
            return noteRepository.DeleteNoteAsync(noteId);
        }

        public async Task<NoteDto> GetNoteByIdAsync(int noteId)
        {
            var data = await noteRepository.GetNoteByIdAsync(noteId);
            if (data == null) return new NoteDto();

            return new NoteDto
            {
                Id = data.Id,
                Title = data.Title,
                Content = data.Content,
                CategoryId = data.CategoryId,
                UserId = data.UserId,
                CreatedOn = data.CreatedOn,
                UpdatedOn = data.UpdatedOn
            };
        }

        public List<Note> GetNotesByUserId(int userId)
        {
            return noteRepository.GetNotesByUserId(userId);
        }

        public Task<List<Note>> GetNotesByUserIdAsync(int userId)
        {
            return noteRepository.GetNotesByUserIdAsync(userId);
        }

        public Task<List<Note>> GetNotesByCategoryIdAsync(int categoryId)
        {
            return noteRepository.GetNotesByCategoryIdAsync(categoryId);
        }

        public Task UpdateNoteAsync(Note note)
        {
            return noteRepository.UpdateNoteAsync(note);
        }
    }
}
