using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs;

public class InscriptionDtoRecord
{
    public record InscriptionDto(
    int Id,
    int StudentId,
    int CourseId,
    DateTime EnrollmentDate,
    string Status,
    decimal AmountPaid
    );

    public record InscriptionDetailDto(
    int Id,
    int CourseId,
    string CourseTitle,
    DateTime EnrollmentDate,
    string Status,
    decimal AmountPaid
    );

}
