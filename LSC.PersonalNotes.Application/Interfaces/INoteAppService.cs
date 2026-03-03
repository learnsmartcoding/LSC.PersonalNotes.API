using LSC.PersonalNotes.Application.DTOs;
using LSC.PersonalNotes.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace LSC.PersonalNotes.Application.Interfaces
{
    public interface INoteAppService
    {
        Task<IEnumerable<CategoryDto>> GetCategoriesAsync();
        Task<CategoryDto?> GetCategoryByIdAsync(int id);
        Task<List<CategoryDto>> GetCategoriesByUserAsync(int userId);
        Task<IEnumerable<NoteDto>> GetNotesByCategoryAsync(int categoryId, int userId);
        Task<IEnumerable<NoteDto>> GetNotesByUserAsync(int userId);
       

        Task<CategoryDto> CreateCategoryAsync(CreateCategoryDto dto, int userId);
        Task<bool> UpdateCategoryAsync(int id, UpdateCategoryDto dto);
        Task<bool> DeleteCategoryAsync(int id);


       
        
        Task<NoteDto?> GetNoteByIdAsync(int id);
        Task<NoteDto> CreateNoteAsync(CreateNoteDto dto, int userId);
        Task<bool> UpdateNoteAsync(int id, UpdateNoteDto dto);
        Task<bool> DeleteNoteAsync(int id);

        // UserProfile
        Task<IEnumerable<UserProfileDto>> GetUserProfilesAsync();
        Task<UserProfileDto?> GetUserProfileByIdAsync(int id);
        Task<UserProfileDto?> GetUserProfileByEmailIdAsync(string id);
        Task<UserProfileDto> CreateUserProfileAsync(CreateUserProfileDto dto);
        Task<bool> UpdateUserProfileAsync(int id, UpdateUserProfileDto dto);
        Task<bool> DeleteUserProfileAsync(int id);
    }

}
