using AutoMapper;
using LSC.PersonalNotes.Application.DTOs;
using LSC.PersonalNotes.Application.Interfaces;
using LSC.PersonalNotes.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace LSC.PersonalNotes.Application.Services
{
    public class NoteAppService : INoteAppService
    {
        private readonly INotesAppRepository _repository;
        private readonly IMapper _mapper;

        public NoteAppService(INotesAppRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<CategoryDto>> GetCategoriesAsync()
        {
            var categories = await _repository.GetCategoriesAsync();
            return _mapper.Map<IEnumerable<CategoryDto>>(categories);
        }

        public async Task<CategoryDto?> GetCategoryByIdAsync(int id)
        {
            var category = await _repository.GetCategoryByIdAsync(id);
            return category is null ? null : _mapper.Map<CategoryDto>(category);
        }

        public async Task<IEnumerable<NoteDto>> GetNotesByCategoryAsync(int categoryId, int userId)
        {
            var notes = await _repository.GetNotesByCategoryAndUserAsync(categoryId, userId);
            return _mapper.Map<IEnumerable<NoteDto>>(notes);
        }

        public async Task<IEnumerable<NoteDto>> GetNotesByUserAsync(int userId)
        {
            var notes = await _repository.GetNotesByUserAsync(userId);
            return _mapper.Map<IEnumerable<NoteDto>>(notes);
        }

        public async Task<NoteDto?> GetNoteByIdAsync(int id)
        {
            var note = await _repository.GetNoteByIdAsync(id);
            return note is null ? null : _mapper.Map<NoteDto>(note);
        }

        public async Task<NoteDto> CreateNoteAsync(CreateNoteDto dto, int userId)
        {
            var entity = _mapper.Map<Note>(dto);
            entity.UserId = userId;

            var created = await _repository.CreateNoteAsync(entity);
            return _mapper.Map<NoteDto>(created);
        }

        public async Task<bool> UpdateNoteAsync(int id, UpdateNoteDto dto)
        {
            var note = await _repository.GetNoteByIdAsync(id);
            if (note == null) return false;

            note.Title = dto.Title;
            note.Content = dto.Content;
            note.CategoryId = dto.CategoryId;

            return await _repository.UpdateNoteAsync(note);
        }

        public async Task<bool> DeleteNoteAsync(int id)
        {
            var note = await _repository.GetNoteByIdAsync(id);
            if (note == null) return false;

            return await _repository.DeleteNoteAsync(id);
        }

        public async Task<CategoryDto> CreateCategoryAsync(CreateCategoryDto dto, int userId)
        {
            var entity = _mapper.Map<Category>(dto);
            entity.UserId = userId;

            var created = await _repository.CreateCategoryAsync(entity);
            return _mapper.Map<CategoryDto>(created);
        }

        public async Task<bool> UpdateCategoryAsync(int id, UpdateCategoryDto dto)
        {
            var category = await _repository.GetCategoryByIdAsync(id);
            if (category == null) return false;

            category.Name = dto.Name;
            await _repository.UpdateCategoryAsync(category);
            return true;
        }

        public async Task<bool> DeleteCategoryAsync(int id)
        {
            var category = await _repository.GetCategoryByIdAsync(id);
            if (category == null) return false;

            await _repository.DeleteCategoryAsync(id);
            return true;
        }

        // --------------------------
        // UserProfile
        // --------------------------
        public async Task<IEnumerable<UserProfileDto>> GetUserProfilesAsync()
        {
            var users = await _repository.GetUserProfilesAsync();
            return _mapper.Map<IEnumerable<UserProfileDto>>(users);
        }

        public async Task<UserProfileDto?> GetUserProfileByIdAsync(int id)
        {
            var user = await _repository.GetUserProfileByIdAsync(id);
            return user is null ? null : _mapper.Map<UserProfileDto>(user);
        }

        public async Task<UserProfileDto?> GetUserProfileByEmailIdAsync(string id)
        {
            var user = await _repository.GetUserProfileByEmailIdAsync(id);
            return user is null ? null : _mapper.Map<UserProfileDto>(user);
        }

        public async Task<UserProfileDto> CreateUserProfileAsync(CreateUserProfileDto dto)
        {
            var entity = _mapper.Map<UserProfile>(dto);
            var created = await _repository.CreateUserProfileAsync(entity);
            return _mapper.Map<UserProfileDto>(created);
        }

        public async Task<bool> UpdateUserProfileAsync(int id, UpdateUserProfileDto dto)
        {
            var user = await _repository.GetUserProfileByIdAsync(id);
            if (user == null) return false;

            user.DisplayName = dto.DisplayName;
            user.FirstName = dto.FirstName;
            user.LastName = dto.LastName;
            user.ProfileImageUrl = dto.ProfileImageUrl;

            return await _repository.UpdateUserProfileAsync(user);
        }

        public async Task<bool> DeleteUserProfileAsync(int id)
        {
            var user = await _repository.GetUserProfileByIdAsync(id);
            if (user == null) return false;
            return await _repository.DeleteUserProfileAsync(id);
        }

        public async Task<List<CategoryDto>> GetCategoriesByUserAsync(int userId)
        {
            var categories = await _repository.GetCategoriesByUserAsync(userId);
            return _mapper.Map<List<CategoryDto>>(categories);
        }
    }

}
