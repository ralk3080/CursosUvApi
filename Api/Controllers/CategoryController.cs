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
    public class CategoryController(IRepository<Category> repository, IMapper mapper, CategoryFactory categoryFactory) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var categories = await repository.GetAllAsync();
            var categoriesDTO = categoryFactory.ToDtos(categories);
            return Ok(categoriesDTO);
        }


        [HttpGet("GetById/{idCategory}")]
        public async Task<IActionResult> GetById(int idCategory)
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

            var categoryDto = categoryFactory.ToDto(category);

            return Ok(categoryDto);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] CreateCategoryDto category, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            //var addCategory = mapper.Map<Category>(category);
            var addCategory = categoryFactory.ToEntity(category);

            await repository.AddAsync(addCategory);
            await repository.SaveChangesAsync(cancellationToken);

            //var createdCategory = mapper.Map<CategoryDto>(addCategory);
            var createdCategory = categoryFactory.ToDto(addCategory);

            return CreatedAtAction(
                nameof(GetById),
                new { idCategory = createdCategory.Id },
                createdCategory
            );
        }

        [HttpPut("UpdateCategory/{idCategory}")]
        public async Task<IActionResult> Update(int idCategory, [FromBody] UpdateCategoryDto dto)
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

            // Mapear sobre la entidad existente
            mapper.Map(dto, entity);

            repository.Update(entity);
            await repository.SaveChangesAsync();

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
            await repository.SaveChangesAsync(cancellationToken);
            return NoContent();

        }
    }
}
