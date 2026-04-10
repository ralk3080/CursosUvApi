using System;
using System.Collections.Generic;
using System.Text;
using static Application.DTOs.InscriptionDtoRecord;

namespace Application.DTOs;

public class StudentDtoRecords
{
    public record StudentDto(
    int Id,
    string FirstName,
    string LastName,
    string Email
    );

    public record StudentWithInscriptionsDto(
    int Id,
    string FirstName,
    string LastName,
    IEnumerable<InscriptionDetailDto> Inscriptions
);

    public record CreateStudentDto(
        string FirstName,
        string LastName,
        string Email
    );

    public record UpdateStudentDto(
        string FirstName,
        string LastName,
        string Email
    );

}
