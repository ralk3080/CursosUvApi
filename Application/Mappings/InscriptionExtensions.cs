using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using static Application.DTOs.InscriptionDtoRecord;

namespace Application.Mappings;

public static class InscriptionExtensions
{
    public static InscriptionDto ToDto(this Inscription inscription)
        => new(
            inscription.Id,
            inscription.StudentId,
            inscription.CourseId,
            inscription.EnrollmentDate,
            inscription.Status.ToString(),
            inscription.AmountPaid
        );

    public static InscriptionDetailDto ToDetailDto(this Inscription inscription)
        => new(
            inscription.Id,
            inscription.CourseId,
            inscription.Course?.Title ?? string.Empty,
            inscription.EnrollmentDate,
            inscription.Status.ToString(),
            inscription.AmountPaid
        );

    public static IEnumerable<InscriptionDto> ToDtoList(
        this IEnumerable<Inscription> inscriptions)
        => inscriptions.Select(i => i.ToDto());
}
