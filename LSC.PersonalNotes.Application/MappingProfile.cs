using AutoMapper;
using LSC.PersonalNotes.Application.DTOs;
using LSC.PersonalNotes.Domain.Entities;


namespace LSC.PersonalNotes.Application
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // ------------------------
            // UserProfile
            // ------------------------
            CreateMap<UserProfile, UserProfileDto>().ReverseMap();
            CreateMap<CreateUserProfileDto, UserProfile>();
            CreateMap<UpdateUserProfileDto, UserProfile>();

            // ------------------------
            // Category
            // ------------------------
            CreateMap<Category, CategoryDto>().ReverseMap();
            CreateMap<CreateCategoryDto, Category>();
            CreateMap<UpdateCategoryDto, Category>();

            // ------------------------
            // Note
            // ------------------------
            CreateMap<Note, NoteDto>().ReverseMap();
            CreateMap<CreateNoteDto, Note>();
            CreateMap<UpdateNoteDto, Note>();
        }
    }
}
