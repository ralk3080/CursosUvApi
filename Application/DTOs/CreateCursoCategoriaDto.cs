using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs;

public record CreateCursoCategoriaDto
{
    public required string Title { get; set; }
   
    public string? Description { get; set; }
    public decimal Price { get; set; }
}
