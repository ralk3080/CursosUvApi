using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs;

public record CategoriaConCursosDto(
    int Id,
    string Name,
    string? Description,
    bool Active,
    IEnumerable<CursoResumenDto> Courses
);
