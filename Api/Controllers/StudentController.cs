using Application.Common.Models;
using Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using static Application.DTOs.StudentDtoRecords;

namespace Api.Controllers
{
    public class StudentController(IStudentService service) : BaseApiController
    {
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<StudentDto>>), 200)]
        public async Task<ActionResult<ApiResponse<IEnumerable<StudentDto>>>> Get()
        {
            var students = await service.GetAllAsync();
            return Success(students);
        }

        [HttpGet("GetById/{idStudent}")]
        [ProducesResponseType(typeof(ApiResponse<StudentDto>), 200)]
        [ProducesResponseType(typeof(ApiResponse<object>), 400)]
        public async Task<ActionResult<ApiResponse<StudentWithInscriptionsDto>>> GetById(int idStudent)
        {
            if (idStudent <= 0)
            {
                return BadRequest("El idStudent debe ser mayor a 0");
            }

            var student = await service.GetByIdAsync(idStudent);

            if (student == null)
            {
                return NotFound(new { mensaje = $"Student con {idStudent} no encontrado" });
            }

            return Success(student);
        }

        [HttpGet("paginado")]
        public async Task<ActionResult<ApiResponse<PagedResponse<StudentDto>>>> GetPaginado(
            [FromQuery] QueryParameters parameters,
            CancellationToken cancellationToken = default)
        {
            var studentsPaginados = await service.GetPagedAsync(parameters, cancellationToken);

            var pagedResponse = new PagedResponse<StudentDto>(
                studentsPaginados.Data,
                studentsPaginados.PageNumber,
                studentsPaginados.PageSize,
                studentsPaginados.TotalRecords
            );

            return Success(pagedResponse);
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<StudentDto>>> Post(
            [FromBody] CreateStudentDto studentDto,
            CancellationToken cancellationToken)
        {
            var student = await service.CreateAsync(studentDto, cancellationToken);

            return Created(
                student,
                nameof(GetById),
                new { idStudent = student.Id },
                "Student creado exitosamente"
            );
        }

        [HttpPut("UpdateStudent/{idStudent}")]
        public async Task<ActionResult<ApiResponse<StudentDto>>> Update(
            int idStudent,
            [FromBody] UpdateStudentDto dto,
            CancellationToken cancellationToken)
        {
            var student = await service.UpdateAsync(idStudent, dto, cancellationToken);

            return Success(student, "Student actualizado exitosamente");
        }

        [HttpDelete("DeleteStudent/{idStudent}")]
        public async Task<ActionResult<ApiResponse<object>>> Delete(
            int idStudent,
            CancellationToken cancellationToken)
        {
            await service.DeleteAsync(idStudent, cancellationToken);

            return Success<object>(null!, "Student eliminado exitosamente");
        }
    }
}
