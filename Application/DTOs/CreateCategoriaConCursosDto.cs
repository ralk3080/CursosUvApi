using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs
{
    public record class CreateCategoriaConCursosDto
    {
        public required string Name {  get; set; }
            public string? Description { get; set; }
        public IList<CreateCursoEnCategoriaDto> Cursos { get; set; } = [];
    }
}
