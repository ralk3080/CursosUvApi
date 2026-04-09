using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class Inscription : BaseEntity
    {
        public int StudentId { get; set; }
        public int CourseId { get; set; }
        public DateTime EnrollmentDate { get; set; } = DateTime.UtcNow;
        public InscriptionStatus Status { get; set; } = InscriptionStatus.Pendiente;
        public decimal AmountPaid { get; set; }

        public Student? Student { get; set; }
        public Course? Course { get; set; }
        public ICollection<Progress> ProgressRecords { get; set; } = [];
    }
}
