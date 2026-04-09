using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class Instructor : BaseEntity
    {
        public required string FirstName { get; set; }
        public required string? LastName { get; set; }
        public required string Email { get; set; }
        public string? Bio { get; set; }
        public string? FotoUrl { get; set; }
        public bool Active { get; set; } = true;

        public ICollection<Course> Courses{ get; set; } = [];
    }
}
