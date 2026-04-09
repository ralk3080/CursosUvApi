using Application.DTOs;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Mappings;

public class CategoryFactory
{
    public CategoryDto ToDto(Category category)
        => new(category.Id, category.Name, category.Description, category.Courses != null ? category.Courses.Count : 0);

    public IEnumerable<CategoryDto> ToDtos(IEnumerable<Category> categories)
        => categories.Select(c => ToDto(c));

    public Category ToEntity(CreateCategoryDto createCategoryDto)
        => new() { Name = createCategoryDto.Name, Description = createCategoryDto.Description };

    public void Update(Category category, UpdateCategoryDto updateCategoryDto)
    {
        category.Name = updateCategoryDto.Name;
        category.Description = updateCategoryDto.Description;
    }
}
