using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs;

public record CursoResumenDto
(
    int Id,
    string Title ,
    string? Status ,
    decimal Price 
);
