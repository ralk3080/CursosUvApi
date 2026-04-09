using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class Student : BaseEntity
    {
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required string Email { get; set; }
        public string? PhotoUrl { get; set; }

        // Linked to Identity user (Day 3)
        public string? UserId { get; set; }

        public ICollection<Inscription> Inscriptions { get; set; } = [];
    }
}
