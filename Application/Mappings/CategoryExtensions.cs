using Application.DTOs;
using Domain.Entities;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Mappings
{
    public static class CategoryExtensions
    {
        public static CategoryDto ToDto(this Category category)
            => new(
                Id: category.Id,
                Name: category.Name,
                Description: category.Description,
                Active: category.Active,
                TotalCursos: category.Courses?.Count ?? 0
                );

        public static IEnumerable<CategoryDto> ToDtoList(
            this IEnumerable<Category> categories)
            => categories.Select(c => c.ToDto());

        public static CategoriaConCursosDto ToDtoConCursos(this Category categoria)
        => new(
            categoria.Id,
            categoria.Name,
            categoria.Description,
            categoria.Active,
            categoria.Courses?.Select(curso=>curso.ToCursoResumenDto()) ?? []
            );
        public static CursoResumenDto ToCursoResumenDto(this Course curso)
        => new(
            Id: curso.Id,
            Title: curso.Title,
            Status: curso.Status.ToString(),
            Price: curso.Price
            );


        public static Category ToEntity(this CreateCategoryDto categoryDto)
            => new()
            {
                Name = categoryDto.Name,
                Description = categoryDto.Description,
                Active = categoryDto.Active
            };

        public static Course ToCursoEntity(
        this CreateCursoEnCategoriaDto cursoDto, int categoriaId, int instructorId)
        => new()
        {
            Title = cursoDto.Titulo.Trim(),
            Description = cursoDto.Descripcion?.Trim(),
            Price = cursoDto.Precio,
            Level = cursoDto.Nivel,
            Status = CourseStatus.Draft,
            CategoryId = categoriaId,
            InstructorId = instructorId
        };

        public static void ApplyUpdate(this Category category, UpdateCategoryDto updateCategoryDto)
        {
            category.Name = updateCategoryDto.Name;
            category.Description = updateCategoryDto.Description;
            category.Active = updateCategoryDto.Active;
        }
    }
}
