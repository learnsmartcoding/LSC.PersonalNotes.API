using LSC.PersonalNotes.Application.Dtos;
using LSC.PersonalNotes.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace LSC.PersonalNotes.Application.Interfaces
{
    public interface ICategoryService
    {
        List<Category> GetCategoriesByUserId(int userId);

        Task<List<Category>> GetCategoriesByUserIdAsync(int userId);
        Task<CategoryDto> GetCategoryByIdAsync(int categoryId);
        Task AddCategoryAsync(CreateCategoryDto category);
        Task UpdateCategoryAsync(Category category);
        Task DeleteCategoryAsync(int categoryId);
    }
}
