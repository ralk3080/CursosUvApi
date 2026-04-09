using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs
{
    public record UpdateInstructorDto
    {
        public required string FirstName { get; init; }
        public required string LastName { get; init; }
        public string? Email { get; init; }
    }
}
