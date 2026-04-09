using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class Lesson : BaseEntity
    {
        public required string Title { get; set; }
        public string? VideoUrl { get; set; }
        public string? Content { get; set; }
        public int Order { get; set; }
        public int DurationMinutes { get; set; }
        public bool IsFree { get; set; }

        public int ModuleId { get; set; }
        public Module? Module { get; set; }

        public ICollection<Progress> ProgressRecords { get; set; } = [];
    }
}

