using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using static Application.DTOs.StudentDtoRecords;

namespace Application.Mappings
{
    public static class StudentExtensions
    {
        public static StudentDto ToDto(this Student student)
            => new(
                Id: student.Id,
                FirstName: student.FirstName,
                LastName: student.LastName,
                Email: student.Email
            );
        public static StudentWithInscriptionsDto ToDtoWithInscriptions(this Student student)
        {
            return new StudentWithInscriptionsDto(
                student.Id,
                student.FirstName,
                student.LastName,
                student.Inscriptions.Select(i => i.ToDetailDto())
            );
        }
        public static IEnumerable<StudentDto> ToDtoList(
            this IEnumerable<Student> students)
            => students.Select(s => s.ToDto());

        public static Student ToEntity(this CreateStudentDto dto)
            => new()
            {
                FirstName = dto.FirstName.Trim(),
                LastName = dto.LastName.Trim(),
                Email = dto.Email.Trim(),
            };

        public static void ApplyUpdate(
            this Student student,
            UpdateStudentDto dto)
        {
            student.FirstName = dto.FirstName.Trim();
            student.LastName = dto.LastName.Trim();
        }
    }
}
