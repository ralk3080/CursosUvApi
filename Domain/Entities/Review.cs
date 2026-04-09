using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class Review : BaseEntity
    {
        public int StudentId { get; set; }
        public int CourseId { get; set; }
        public int Rating { get; set; } // 1 to 5
        public string? Comment { get; set; }
        public DateTime CreatedAtDate { get; set; } = DateTime.UtcNow;

        public Student? Student { get; set; }
        public Course? Course { get; set; }
    }
}
