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

        Task<IEnumerable<NoteDto>> GetNotesByCategoryAsync(int categoryId, int userId);
        Task<IEnumerable<NoteDto>> GetNotesByUserAsync(int userId);
       

        Task<CategoryDto> CreateCategoryAsync(CreateCategoryDto dto, int userId);
        Task<bool> UpdateCategoryAsync(int id, UpdateCategoryDto dto);
        Task<bool> DeleteCategoryAsync(int id);


       
        
        Task<NoteDto?> GetNoteByIdAsync(int id);
        Task<NoteDto> CreateNoteAsync(CreateNoteDto dto, int userId);
        Task<bool> UpdateNoteAsync(int id, UpdateNoteDto dto);
        Task<bool> DeleteNoteAsync(int id);
    }

}
