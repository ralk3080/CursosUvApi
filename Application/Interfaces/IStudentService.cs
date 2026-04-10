using Application.Common.Models;
using Application.DTOs;
using static Application.DTOs.StudentDtoRecords;

namespace Application.Interfaces;

public interface IStudentService
{
    // Lectura
    Task<IEnumerable<StudentDto>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<PagedResult<StudentDto>> GetPagedAsync(
        QueryParameters parameters,
        CancellationToken cancellationToken = default);

    Task<StudentWithInscriptionsDto?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default);

    // Escritura
    Task<StudentDto> CreateAsync(
        CreateStudentDto studentDto,
        CancellationToken cancellationToken = default
    );

    Task<StudentDto> UpdateAsync(
        int id,
        UpdateStudentDto studentDto,
        CancellationToken cancellationToken = default
    );

    Task DeleteAsync(
        int id,
        CancellationToken cancellationToken = default
    );
}