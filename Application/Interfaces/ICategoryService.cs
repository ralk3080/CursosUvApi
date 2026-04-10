using Application.Common.Models;
using Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces;

public interface ICategoryService
{
    //Lectura
    Task<IEnumerable<CategoryDto>> GetAllAsync(
        bool soloActiva = true,
        CancellationToken cancellationToken = default);

    Task<PagedResult<CategoryDto>> GetPagedAsync(
        QueryParameters parameters,
        CancellationToken cancellationToken = default);

    Task<CategoryDto?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default);

    //Escritura
    Task<CategoryDto> CreateAsync(
        CreateCategoryDto categoryDto,
        CancellationToken cancellationToken = default
        );

    Task<CategoryDto> UpdateAsync(
        int id, UpdateCategoryDto categoryDto,
        CancellationToken cancellationToken = default
        );

    Task DeleteAsync(
        int id,
        CancellationToken cancellationToken = default
        );
    
}
