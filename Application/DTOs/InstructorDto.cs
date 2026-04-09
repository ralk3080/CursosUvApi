using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs
{
    public record InstructorDto(
    int Id,
    string FirstName,
    string LastName,
    string Email
    );
}
