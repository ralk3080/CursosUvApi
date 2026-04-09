using Application.DTOs;
using Domain.Entities;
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

        public static Category ToEntity(this CreateCategoryDto categoryDto)
            => new()
            {
                Name = categoryDto.Name,
                Description = categoryDto.Description,
                Active = categoryDto.Active
            };

        public static void ApplyUpdate(this Category category, UpdateCategoryDto updateCategoryDto)
        {
            category.Name = updateCategoryDto.Name;
            category.Description = updateCategoryDto.Description;
            category.Active = updateCategoryDto.Active;
        }
    }
}
