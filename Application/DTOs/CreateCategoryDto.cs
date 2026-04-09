using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs
{
    public record CreateCategoryDto
    {
        public required string Name { get; init; }
        public string? Description { get; init; }
        public bool Active { get; init; }
    }
}
