using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs;

public record CategoriaExisteDto
(
    bool Exist,
    int? Id,
    string? Name
    );
