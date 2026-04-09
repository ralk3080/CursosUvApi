using Application.Common.Models;
using Application.DTOs;
using Application.Interfaces;
using Application.Mappings;
using AutoMapper;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Persistence.Context;

namespace Api.Controllers;

public class CategoryController(IUnitOfWork unitOfWork ) : BaseApiController
{
    private readonly IRepository<Category> repository = unitOfWork.Repository<Category>();

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<CategoryDto>>),200)]
    public async Task<ActionResult<ApiResponse<IEnumerable<CategoryDto>>>> Get()
    {
        var categories = await unitOfWork.Repository<Category>().GetAllAsync();
        var categoriesDTO = categories.Select(c => c.ToDto());
        return Success(categoriesDTO);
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

        var category = await repository.GetByIdAsync(idCategory);

        if (category == null)
        {
            return NotFound(new { mensaje = $"Categoria con {idCategory} no encontrada"});
        }

        var categoryDto = category.ToDto();

        return Success(categoryDto);
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] CreateCategoryDto category, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        //var addCategory = mapper.Map<Category>(category);
        var addCategory = category.ToEntity();

        await repository.AddAsync(addCategory);
        await unitOfWork.SaveChangesAsync();

        //var createdCategory = mapper.Map<CategoryDto>(addCategory);
        var createdCategory = addCategory.ToDto();

        return CreatedAtAction(
            nameof(GetById),
            new { idCategory = createdCategory.Id },
            createdCategory
        );
    }

    [HttpPut("UpdateCategory/{idCategory}")]
    public async Task<IActionResult> Update(int idCategory, [FromBody] UpdateCategoryDto dto, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var entity = await repository.GetByIdAsync(idCategory);

        if (entity is null)
        {
            return NotFound(new { mensaje = $"Categoria con {idCategory} no encontrada" });
        }

        entity.ApplyUpdate(dto);
        repository.Update(entity);
        await unitOfWork.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("DeleteCategory/{idCategory}")]
    public async Task<IActionResult> Delete(int idCategory, CancellationToken cancellationToken)
    {
        var getCategory = await repository.ExistsAsync(idCategory);
        if (getCategory is false)
        {
            return NotFound();
        }
        await repository.DeleteAsync(idCategory);
        await unitOfWork.SaveChangesAsync();
        return NoContent();

    }
}
