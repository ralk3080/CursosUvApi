using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs
{
    public record CategoryDto(
    int Id,
    string Name,
    string Description,
    bool Active,
    int TotalCursos
    );
}
