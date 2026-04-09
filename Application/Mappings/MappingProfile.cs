using Application.DTOs;
using AutoMapper;
using Domain.Entities;

namespace Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Categoria
        CreateMap<Category, CategoryDto>()
         .ForCtorParam("TotalCursos",
         opt => opt.MapFrom(src => src.Courses != null ? src.Courses.Count : 0));

        CreateMap<CreateCategoryDto, Category>();
        CreateMap<UpdateCategoryDto, Category>();

        //Instructores
        CreateMap<Instructor, InstructorDto>().ReverseMap();
    }
}