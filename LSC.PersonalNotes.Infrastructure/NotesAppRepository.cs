using LSC.PersonalNotes.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using LSC.PersonalNotes.Application.Interfaces;



namespace LSC.PersonalNotes.Infrastructure
{
    public class NotesAppRepository : INotesAppRepository
    {
        private readonly PersonalNotesContext _context;

        public NotesAppRepository(PersonalNotesContext context)
        {
            _context = context;
        }

        // --------------------------
        // User Profile
        // --------------------------
        public async Task<UserProfile?> GetUserProfileByAdObjectIdAsync(string adObjId)
        {
            return await _context.UserProfiles
                .FirstOrDefaultAsync(x => x.AdObjId == adObjId);
        }

        public async Task<UserProfile> CreateUserProfileAsync(UserProfile profile)
        {
            _context.UserProfiles.Add(profile);
            await _context.SaveChangesAsync();
            return profile;
        }

        public async Task<UserProfile?> GetUserProfileByIdAsync(int userId)
        {
            return await _context.UserProfiles.FindAsync(userId);
        }

        public async Task<UserProfile?> GetUserProfileByEmailIdAsync(string emailId)
        {
            var user = await _context.UserProfiles.FirstOrDefaultAsync(f => f.Email == emailId);
            return user;
        }

        public async Task<List<UserProfile>> GetUserProfilesAsync()
        {
            return await _context.UserProfiles.ToListAsync();
        }

        public async Task<bool> UpdateUserProfileAsync(UserProfile profile)
        {
            _context.UserProfiles.Update(profile);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteUserProfileAsync(int userId)
        {
            var entity = await _context.UserProfiles.FindAsync(userId);
            if (entity != null)
            {
                _context.UserProfiles.Remove(entity);
                return await _context.SaveChangesAsync() > 0;
            }
            return false;
        }

        // --------------------------
        // Categories
        // --------------------------
        public async Task<List<Category>> GetCategoriesByUserAsync(int userId)
        {
            return await _context.Categories
                .Where(x => x.UserId == userId)
                .ToListAsync();
        }

     

        public async Task<List<Category>> GetCategoriesAsync()
        {
            return await _context.Categories                
                .ToListAsync();
        }
     

        public async Task<Category?> GetCategoryByIdAsync(int id)
        {
            return await _context.Categories.FindAsync(id);
        }

        public async Task<Category?> GetCategoryByCategoryIdUserIdAsync(int categoryId, int userId)
        {
            return await _context.Categories.Where(w=>w.UserId==userId && w.Id == categoryId).FirstOrDefaultAsync();
        }

        public async Task<Category> CreateCategoryAsync(Category category)
        {
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();
            return category;
        }

        public async Task UpdateCategoryAsync(Category category)
        {
            _context.Categories.Update(category);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteCategoryAsync(int id)
        {
            var entity = await _context.Categories.FindAsync(id);
            if (entity != null)
            {
                _context.Categories.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }

        // --------------------------
        // Notes
        // --------------------------
        public async Task<List<Note>> GetNotesByUserAsync(int userId)
        {
            return await _context.Notes
                .Where(x => x.UserId == userId)
                .ToListAsync();
        }

        public async Task<List<Note>> GetNotesByCategoryAndUserAsync(int categoryId, int userId)
        {
            return await _context.Notes
               .Where(x => x.UserId == userId && x.CategoryId == categoryId)
               .ToListAsync();
        }

        public async Task<Note?> GetNoteByIdAsync(int id)
        {
            return await _context.Notes.FindAsync(id);
        }

        public async Task<Note> CreateNoteAsync(Note note)
        {
            _context.Notes.Add(note);
            await _context.SaveChangesAsync();
            return note;
        }

        public async Task<bool> UpdateNoteAsync(Note note)
        {
            _context.Notes.Update(note);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteNoteAsync(int id)
        {
            var entity = await _context.Notes.FindAsync(id);
            if (entity != null)
            {
                _context.Notes.Remove(entity);
                return await _context.SaveChangesAsync()>0;
            }
            return false;
        }

    }
}
