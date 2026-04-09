using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Persistence.Configurations
{
    public class ProgressConfiguration : IEntityTypeConfiguration<Progress>
    {
        public void Configure(EntityTypeBuilder<Progress> builder)
        {
            builder.ToTable("ProgressRecords");

            // Relationship with Inscription: Cascade (progress depends on enrollment)
            builder.HasOne(p => p.Inscription)
                .WithMany()
                .HasForeignKey(p => p.EnrollmentId)
                .OnDelete(DeleteBehavior.Cascade);

            // Relationship with Lesson: NoAction (avoids cascade cycles)
            // Course → Modules → Lessons → Progress
            // Course → Enrollments → Progress
            builder.HasOne(p => p.Lesson)
                .WithMany()
                .HasForeignKey(p => p.LessonId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
