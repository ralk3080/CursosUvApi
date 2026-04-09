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

public class InstructorController(IUnitOfWork unitOfWork) : BaseApiController
{
    private readonly IRepository<Instructor> repository = unitOfWork.Repository<Instructor>(); 

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<InstructorDto>>), 200)]
    public async Task<ActionResult<ApiResponse<IEnumerable<InstructorDto>>>> Get()
    {
        
        var instructors = await repository.GetAllAsync();
        var instructorsDto = instructors.Select(c => c.ToDto());
        return Success(instructorsDto);

    }
    [HttpGet("GetById/{idInstructor}")]
    [ProducesResponseType(typeof(ApiResponse<InstructorDto>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    public async Task<ActionResult<ApiResponse<InstructorDto>>> GetById(int idInstructor)
    {
        if (idInstructor <= 0)
        {
            return BadRequest("El idCategory debe ser mayor a 0");
        }

        var entity = await repository.GetByIdAsync(idInstructor);

        if (entity == null)
        {
            return NotFound("Categoría no encontrada");
        }
        var intructorDto = entity.ToDto();

        return Success(intructorDto);
    }
    [HttpPost("Add")]
    public async Task<IActionResult> Add(CreateInstructorDto entity, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var addEntity = entity.ToEntity();

        await repository.AddAsync(addEntity);
        await unitOfWork.SaveChangesAsync();

        var createdEntity = addEntity.ToDto();

        return CreatedAtAction(
            nameof(GetById),
            new { idInstructor = createdEntity.Id },
            createdEntity
        );
    }
    [HttpPut("UpdateInstructor/{idInstructor}")]
    public async Task<IActionResult> Update(int idInstructor,[FromBody] UpdateInstructorDto entity)
    {
        var getEntity = await repository.GetByIdAsync(idInstructor);
        if (getEntity is null)
        {
            return NoContent();
        }

        getEntity.ApplyUpdate(entity);
        repository.Update(getEntity);
        await unitOfWork.SaveChangesAsync();


        return NoContent();
    }

    [HttpDelete("DeleteInstructor{idInstructor}")]
    public async Task<IActionResult> Delete(int idInstructor)
    {
        var getEntity = await repository.ExistsAsync(idInstructor);
        if (getEntity is false)
        {
            return NotFound();
        }
        await repository.DeleteAsync(idInstructor);
        return NoContent();

    }
}
