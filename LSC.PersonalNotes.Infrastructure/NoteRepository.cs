using LSC.PersonalNotes.Application.Interfaces;
using LSC.PersonalNotes.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LSC.PersonalNotes.Infrastructure
{
    public class NoteRepository : INoteRepository
    {
        private readonly PersonalNotesDemoContext context;

        public NoteRepository(PersonalNotesDemoContext context)
        {
            this.context = context;
        }

        public async Task AddNoteAsync(Note note)
        {
            context.Notes.Add(note);
            await context.SaveChangesAsync();
        }

        public async Task DeleteNoteAsync(int noteId)
        {
            context.Notes.Remove(new Note { Id = noteId });
            await context.SaveChangesAsync();
        }

        public Task<Note?> GetNoteByIdAsync(int noteId)
        {
            return context.Notes.FindAsync(noteId).AsTask();
        }

        public List<Note> GetNotesByUserId(int userId)
        {
            return context.Notes.Where(w => w.UserId == userId).ToList();
        }

        public Task<List<Note>> GetNotesByUserIdAsync(int userId)
        {
            return context.Notes.Where(w => w.UserId == userId).ToListAsync();
        }

        public Task<List<Note>> GetNotesByCategoryIdAsync(int categoryId)
        {
            return context.Notes.Where(w => w.CategoryId == categoryId).ToListAsync();
        }

        public async Task UpdateNoteAsync(Note note)
        {
            context.Notes.Update(note);
            await context.SaveChangesAsync();
        }
    }
}
