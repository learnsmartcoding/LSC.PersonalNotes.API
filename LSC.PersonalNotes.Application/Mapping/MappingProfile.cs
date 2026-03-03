using AutoMapper;
using LSC.PersonalNotes.Application.Dtos;
using LSC.PersonalNotes.Domain.Entities;

namespace LSC.PersonalNotes.Application.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Note, NoteDto>();
            CreateMap<CreateNoteDto, Note>();
            CreateMap<UpdateNoteDto, Note>();

            CreateMap<Category, CategoryDto>();
            CreateMap<CreateCategoryDto, Category>();
            CreateMap<UpdateCategoryDto, Category>();
        }
    }
}
