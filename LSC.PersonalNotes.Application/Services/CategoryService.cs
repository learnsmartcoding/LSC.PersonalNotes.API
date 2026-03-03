using LSC.PersonalNotes.Application.Dtos;
using LSC.PersonalNotes.Application.Interfaces;
using LSC.PersonalNotes.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace LSC.PersonalNotes.Application.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository categoryRepository;

        public CategoryService(ICategoryRepository categoryRepository)
        {
            this.categoryRepository = categoryRepository;
        }
        public Task AddCategoryAsync(CreateCategoryDto category)
        {
            var cat= new Category()
            {
                Name = category.Name,
                UserId = category.UserId,
                CreatedOn = DateTime.UtcNow
            };
            return categoryRepository.AddCategoryAsync(cat);
        }

        public Task DeleteCategoryAsync(int categoryId)
        {
            return categoryRepository.DeleteCategoryAsync(categoryId);
        }

        public List<Category> GetCategoriesByUserId(int userId)
        {
            return categoryRepository.GetCategoriesByUserId(userId);
        }

        public Task<List<Category>> GetCategoriesByUserIdAsync(int userId)
        {
            return categoryRepository.GetCategoriesByUserIdAsync(userId);
        }

        public async Task<CategoryDto> GetCategoryByIdAsync(int categoryId)
        {
            var data= await categoryRepository.GetCategoryByIdAsync(categoryId);
            var model= data==null?new CategoryDto(): new CategoryDto()
            {
                Id = data.Id,
                Name = data.Name,
                UserId = data.UserId,
                CreatedOn = data.CreatedOn

            };
            return model;
        }

        public Task UpdateCategoryAsync(Category category)
        {
            return categoryRepository.UpdateCategoryAsync(category);
        }
    }
}
