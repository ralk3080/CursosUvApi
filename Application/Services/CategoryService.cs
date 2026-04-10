using Application.Common.Models;
using Application.DTOs;
using Application.Interfaces;
using Application.Mappings;
using Domain.Entities;
using Domain.Exeptions;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Net;
using System.Runtime.InteropServices;
using System.Text;

namespace Application.Services;

public class CategoryService(IUnitOfWork unitOfWork, ILogger<CategoryService> logger) : ICategoryService
{
   

    public async Task<IEnumerable<CategoryDto>> GetAllAsync(bool soloActiva = true, CancellationToken cancellationToken = default)
    {
        logger.LogDebug("Obteniendo categorias: soloActivas " + soloActiva);

        var categorias = soloActiva
            ? await unitOfWork.Repository<Category>()
            .FindAsync(c => c.Active,  cancellationToken)
            : await unitOfWork.Repository<Category>()
            .GetAllAsync(cancellationToken);

        return categorias.ToDtoList();
    }

    public async Task<CategoryDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        logger.LogDebug("Buscando categorias con Id " + id);

        var categoria = await unitOfWork.Repository<Category>()
            .GetByIdAsync(id, cancellationToken);

        return categoria?.ToDto();
    }

    public async Task<PagedResult<CategoryDto>> GetPagedAsync(QueryParameters parameters, CancellationToken cancellationToken = default)
    {
        logger.LogDebug("Buscando categorias paginadas: solo activas");
        var categorias = await unitOfWork.Repository<Category>()
            .GetPagedAsync(parameters, cancellationToken);

        return new PagedResult<CategoryDto>(
            categorias.Data.ToDtoList(),
            categorias.TotalRecords,
            categorias.PageNumber,
            categorias.PageSize
            );

    }

    public async Task<CategoryDto> CreateAsync(CreateCategoryDto categoryDto, CancellationToken cancellationToken = default)
    {
        await ValidarNombreUnicoAsync(categoryDto.Name, null, cancellationToken);

        var categoria = categoryDto.ToEntity();
        await unitOfWork.Repository<Category>()
            .AddAsync(categoria, cancellationToken);

        await unitOfWork.SaveChangesAsync();

        return categoria.ToDto();
    }

    private async Task<Category> ObtenerOEnviarException(int id, CancellationToken cancellationToken = default)
    {
        var categoria = await unitOfWork.Repository<Category>()
            .GetByIdAsync(id, cancellationToken);

        if (categoria == null)
            throw new AppException("Categoria no encontrada con el Id: " + id, HttpStatusCode.NotFound);

        return categoria;
    }

    public async Task<CategoryDto> UpdateAsync(int id, UpdateCategoryDto categoriaDto, CancellationToken cancellationToken = default)
    {
        var categoria = await ObtenerOEnviarException(id, cancellationToken);

        // Si el nombre ha cambiado, validar que el nuevo nombre sea único
        if (!categoria.Name.Equals(categoriaDto.Name, StringComparison.OrdinalIgnoreCase))
        {
            await ValidarNombreUnicoAsync(categoriaDto.Name, id, cancellationToken);
        }

        categoria.ApplyUpdate(categoriaDto);

        unitOfWork.Repository<Category>().Update(categoria);
        await unitOfWork.SaveChangesAsync();

        return categoria.ToDto();
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var categoria = await ObtenerOEnviarException(id, cancellationToken);

        var tieneCursos = await unitOfWork.Repository<Course>()
            .ExistsAsync(c => c.CategoryId == id, cancellationToken);

        if (tieneCursos)
        {
            throw new AppException("No se puede eliminar la categoria porque tiene cursos asociados", HttpStatusCode.BadRequest);
        }

        await unitOfWork.Repository<Category>().DeleteAsync(id, cancellationToken);
        await unitOfWork.SaveChangesAsync();

    }

    private async Task ValidarNombreUnicoAsync(
     string nombre,
     int? excludeId,
     CancellationToken cancellationToken = default)
    {

        var nombreNormalizado = nombre.Trim().ToLower();

        var existe = await unitOfWork.Repository<Category>()
            .ExistsAsync(c => c.Name.ToLower() == nombreNormalizado
                            && (excludeId == null || c.Id != excludeId),
                cancellationToken);

        if (existe)
            throw new AppException("Ya existe una categoría con el nombre " + nombre,
                HttpStatusCode.Conflict);

    }

}
