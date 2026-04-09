using Application.DTOs;
using Application.Interfaces;
using Application.Mappings;
using AutoMapper;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Persistence.Context;

namespace Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InstructorController(IRepository<Instructor> repository,  IMapper mapper, InstructorFactory instructorFactory) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            
            var instructors = await repository.GetAllAsync();
            //var instructorsDto = mapper.Map<IEnumerable<InstructorDto>>(instructors);
            var instructorsDto = instructorFactory.ToDtos(instructors);
            return Ok(instructorsDto);

        }
        [HttpGet("GetById/{idInstructor}")]
        public async Task<IActionResult> GetById(int idInstructor)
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
            var intructorDto = instructorFactory.ToDto(entity);

            return Ok(intructorDto);
        }
        [HttpPost("Add")]
        public async Task<IActionResult> Add(InstructorDto entity, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var addEntity = mapper.Map<Instructor>(entity);

            await repository.AddAsync(addEntity);
            await repository.SaveChangesAsync(cancellationToken);

            var createdEntity = instructorFactory.ToDto(addEntity);

            return CreatedAtAction(
                nameof(GetById),
                new { idInstructor = createdEntity.Id },
                createdEntity
            );
        }
        [HttpPut("UpdateInstructor/{idInstructor}")]
        public async Task<IActionResult> Update(int idInstructor, Instructor entity)
        {
            var getEntity = await repository.GetByIdAsync(idInstructor);
            if (getEntity is null)
            {
                return NoContent();
            }
            getEntity.FirstName = entity.FirstName;
            getEntity.LastName = entity.LastName;

            repository.Update(getEntity);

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
}
