using Application.Common.Models;
using Application.DTOs;
using Application.Interfaces;
using Application.Mappings;
using Application.Services;
using AutoMapper;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Persistence.Context;

namespace Api.Controllers;

public class CategoryController(ICategoryService service) : BaseApiController
{
    //private readonly IRepository<Category> repository = unitOfWork.Repository<Category>();

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<CategoryDto>>),200)]
    public async Task<ActionResult<ApiResponse<IEnumerable<CategoryDto>>>> Get()
    {
        var categories = await service.GetAllAsync();
        return Success(categories);
    }


    [HttpGet("GetById/{idCategory}")]
    [ProducesResponseType(typeof(ApiResponse<CategoryDto>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    public async Task<ActionResult<ApiResponse<CategoryDto>>> GetById(int idCategory)
    {
        if (idCategory <= 0)
        {
            return BadRequest("El idCategory debe ser mayor a 0");
        }

        var category = await service.GetByIdAsync(idCategory);

        if (category == null)
        {
            return NotFound(new { mensaje = $"Categoria con {idCategory} no encontrada"});
        }


        return Success(category);
    }

    [HttpGet("paginado")]
    public async Task<ActionResult<ApiResponse<PagedResponse<CategoryDto>>>> GetPaginado(
    [FromQuery] QueryParameters parameters, CancellationToken cancellationToken = default)
    {

        var categoriasPaginadas = await service.GetPagedAsync(parameters, cancellationToken);

        var pagedResponse = new PagedResponse<CategoryDto>(categoriasPaginadas.Data, categoriasPaginadas.PageNumber,
            categoriasPaginadas.PageSize, categoriasPaginadas.TotalRecords);

        return Success(pagedResponse);
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<CategoryDto>>> Post([FromBody] CreateCategoryDto categoriaDto, CancellationToken cancellationToken)
    {

        var categoria = await service.CreateAsync(categoriaDto, cancellationToken);
        return Created(categoria, nameof(GetById), new { idCategory = categoria.Id }, "Categoría Creada exitosamente");

    }

    [HttpPut("UpdateCategory/{idCategory}")]
    public async Task<ActionResult<ApiResponse<CategoryDto>>> Update(int idCategory, [FromBody] UpdateCategoryDto dto, CancellationToken cancellationToken)
    {
        var categoria = await service.UpdateAsync(idCategory, dto, cancellationToken);

        return Success(categoria, "Categoria actualizada exitosamente");
    }

    [HttpDelete("DeleteCategory/{idCategory}")]
    public async Task<ActionResult<ApiResponse<object>>> Delete(int idCategory, CancellationToken cancellationToken)
    {
        await service.DeleteAsync(idCategory, cancellationToken);
        return Success<object>(null!, "Categoria eliminada exitosamente");

    }
}
