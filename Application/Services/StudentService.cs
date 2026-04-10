using Application.Common.Models;
using Application.Interfaces;
using Application.Mappings;
using Domain.Entities;
using Domain.Exeptions;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using static Application.DTOs.StudentDtoRecords;

namespace Application.Services
{
    public class StudentService(IUnitOfWork unitOfWork, ILogger<StudentService> logger) : IStudentService
    {
        public async Task<IEnumerable<StudentDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            logger.LogDebug("Obteniendo estudiantes");

            var students = await unitOfWork.Repository<Student>()
                .GetAllAsync(cancellationToken);

            return students.ToDtoList();
        }

        public async Task<StudentWithInscriptionsDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            logger.LogDebug("Buscando estudiante con Id " + id);

            var student = await unitOfWork.Repository<Student>()
            .GetByIdAsync(
                id,
                s => s.Inscriptions
            );

            return student?.ToDtoWithInscriptions();
        }

        public async Task<PagedResult<StudentDto>> GetPagedAsync(QueryParameters parameters, CancellationToken cancellationToken = default)
        {
            logger.LogDebug("Buscando estudiantes paginados");

            var students = await unitOfWork.Repository<Student>()
                .GetPagedAsync(parameters, cancellationToken);

            return new PagedResult<StudentDto>(
                students.Data.ToDtoList(),
                students.TotalRecords,
                students.PageNumber,
                students.PageSize
            );
        }

        public async Task<StudentDto> CreateAsync(CreateStudentDto studentDto, CancellationToken cancellationToken = default)
        {
            var student = studentDto.ToEntity();

            await unitOfWork.Repository<Student>()
                .AddAsync(student, cancellationToken);

            await unitOfWork.SaveChangesAsync();

            return student.ToDto();
        }

        private async Task<Student> ObtenerOEnviarException(int id, CancellationToken cancellationToken = default)
        {
            var student = await unitOfWork.Repository<Student>()
                .GetByIdAsync(id, cancellationToken);

            if (student == null)
                throw new AppException("Estudiante no encontrado con el Id: " + id, HttpStatusCode.NotFound);

            return student;
        }

        public async Task<StudentDto> UpdateAsync(int id, UpdateStudentDto dto, CancellationToken cancellationToken = default)
        {
            var student = await ObtenerOEnviarException(id, cancellationToken);

            student.ApplyUpdate(dto);

            unitOfWork.Repository<Student>().Update(student);
            await unitOfWork.SaveChangesAsync();

            return student.ToDto();
        }

        public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var student = await ObtenerOEnviarException(id, cancellationToken);

            var tieneInscriptions = await unitOfWork.Repository<Inscription>()
                .ExistsAsync(i => i.StudentId == id, cancellationToken);

            if (tieneInscriptions)
            {
                throw new AppException(
                    "No se puede eliminar el estudiante porque tiene inscripciones asociadas",
                    HttpStatusCode.BadRequest
                );
            }

            await unitOfWork.Repository<Student>().DeleteAsync(id, cancellationToken);
            await unitOfWork.SaveChangesAsync();
        }
    }
}
