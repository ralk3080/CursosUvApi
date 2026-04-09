using System;
using System.Collections.Generic;
using System.Text;
using static System.Collections.Specialized.BitVector32;

namespace Domain.Entities
{
    public class Progress : BaseEntity
    {
        public int EnrollmentId { get; set; }
        public int LessonId { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime? CompletedDate { get; set; }

        public Inscription? Inscription{ get; set; }
        public Lesson? Lesson { get; set; }
    }
}
