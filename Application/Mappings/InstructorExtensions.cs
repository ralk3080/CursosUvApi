using Application.DTOs;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Mappings
{
    public static class InstructorExtensions
    {
        public static InstructorDto ToDto(this Instructor instructor)
            => new(
                Id: instructor.Id,
                FirstName: instructor.FirstName,
                LastName: instructor.LastName,
                Email: instructor.Email
                );

        public static Instructor ToEntity(this CreateInstructorDto createInstructorDto)
            => new()
            {
                FirstName = createInstructorDto.FirstName,
                LastName = createInstructorDto.LastName,
                Email = createInstructorDto.Email
            };

        public static void ApplyUpdate(this Instructor instructor, UpdateInstructorDto updateInstructorDto)
        {
            instructor.FirstName = updateInstructorDto.FirstName;
            instructor.LastName = updateInstructorDto.LastName;
            instructor.Email = updateInstructorDto.Email;
        }
    }
}
