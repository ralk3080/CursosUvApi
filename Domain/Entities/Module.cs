using System;
using System.Collections.Generic;
using System.Text;
using static System.Collections.Specialized.BitVector32;

namespace Domain.Entities
{
    public class Module : BaseEntity
    {
        public required string Title { get; set; }
        public int Order { get; set; }
        public int DurationMinutes { get; set; }

        public int CourseId { get; set; }
        public Course? Course { get; set; }

        public ICollection<Lesson> Lessons { get; set; } = [];
    }
}
