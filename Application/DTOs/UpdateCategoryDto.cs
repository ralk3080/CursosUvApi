using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs
{
    public class UpdateCategoryDto
    {
        public required string Name { get; set; }
        public string? Description { get; set; }
        public bool Active { get; init; }
    }
}
