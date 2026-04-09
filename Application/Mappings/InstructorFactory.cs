using Application.DTOs;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Mappings;

public class InstructorFactory
{
    public InstructorDto ToDto(Instructor instructor)
        => new(instructor.Id, instructor.FirstName, instructor.LastName, instructor.Email);

    public IEnumerable<InstructorDto> ToDtos(IEnumerable<Instructor> instructors)
        => instructors.Select(c => ToDto(c));

    public Instructor ToEntity(CreateInstructorDto createInstructorDto)
        => new() { FirstName = createInstructorDto.FirstName, LastName = createInstructorDto.LastName, Email = createInstructorDto.Email};

    public void Update(Instructor instructor, UpdateInstructorDto updateInstructorDto)
    {
        instructor.FirstName = updateInstructorDto.FirstName;
        instructor.LastName = updateInstructorDto.LastName;
        instructor.Email = updateInstructorDto.Email;
    }
}
