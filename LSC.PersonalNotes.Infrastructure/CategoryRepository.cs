using LSC.PersonalNotes.Application.Interfaces;
using LSC.PersonalNotes.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace LSC.PersonalNotes.Infrastructure
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly PersonalNotesDemoContext context;

        public CategoryRepository(PersonalNotesDemoContext context)
        {
            this.context = context;
        }
        public async Task AddCategoryAsync(Category category)
        {
            context.Categories.Add(category);
           await context.SaveChangesAsync();
        }

        public async Task DeleteCategoryAsync(int categoryId)
        {
            context.Categories.Remove(new Category { Id = categoryId });
            await context.SaveChangesAsync();
        }

        public List<Category> GetCategoriesByUserId(int userId)
        {
            var data = context.Categories.Where(w => w.UserId == userId).ToList();
            return data;
        }

        public Task<List<Category>> GetCategoriesByUserIdAsync(int userId)
        {
            var data = context.Categories.Where(w=> w.UserId == userId).ToListAsync();
            return data;
        }

        public Task<Category?> GetCategoryByIdAsync(int categoryId)
        {
            var data = context.Categories.AsNoTracking().FirstOrDefaultAsync(f => f.Id == categoryId);
            return data;
        }

        public async Task UpdateCategoryAsync(Category category)
        {
            context.Categories.Update(category);
            await context.SaveChangesAsync();
        }
    }
}
