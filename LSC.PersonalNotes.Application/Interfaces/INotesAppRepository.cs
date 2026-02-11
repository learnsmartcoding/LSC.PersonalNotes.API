using LSC.PersonalNotes.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace LSC.PersonalNotes.Application.Interfaces
{
    public interface INotesAppRepository
    {
        // User Profile
        Task<UserProfile?> GetUserProfileByAdObjectIdAsync(string adObjId);
        Task<UserProfile> CreateUserProfileAsync(UserProfile profile);

        // Categories
        Task<List<Category>> GetCategoriesAsync();
        
        Task<Category?> GetCategoryByCategoryIdUserIdAsync(int categoryId, int userId);
        Task<List<Category>> GetCategoriesByUserAsync(int userId);
        Task<Category?> GetCategoryByIdAsync(int id);
        Task<Category> CreateCategoryAsync(Category category);
        Task UpdateCategoryAsync(Category category);
        Task DeleteCategoryAsync(int id);

        // Notes
        Task<List<Note>> GetNotesByUserAsync(int userId);
        Task<List<Note>> GetNotesByCategoryAndUserAsync(int categoryId, int userId);
        Task<Note?> GetNoteByIdAsync(int id);
        Task<Note> CreateNoteAsync(Note note);
        Task<bool> UpdateNoteAsync(Note note);
        Task<bool> DeleteNoteAsync(int id);
    }
}
