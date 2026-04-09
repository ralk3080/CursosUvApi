using Domain.Enums;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Persistence.Configurations
{
    public class CourseConfiguration : IEntityTypeConfiguration<Course>
    {
        public void Configure(EntityTypeBuilder<Course> builder)
        {
            builder.ToTable("Courses");

            builder.Property(c => c.Title).IsRequired().HasMaxLength(200);
            builder.Property(c => c.Description).HasMaxLength(2000);
            builder.Property(c => c.Price).HasColumnType("decimal(10,2)");
            builder.Property(c => c.Tags).HasMaxLength(500);

            // Enum stored as string (more readable in DB)
            builder.Property(c => c.Level)
                .HasConversion<string>()
                .HasMaxLength(20);

            builder.Property(c => c.Status)
                .HasConversion<string>()
                .HasMaxLength(20);

            // Relationships
            builder.HasOne(c => c.Category)
                .WithMany(cat => cat.Courses)
                .HasForeignKey(c => c.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(c => c.Instructor)
                .WithMany(i => i.Courses)
                .HasForeignKey(c => c.InstructorId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasData(
            [
                new Course { Id = 1, Title = "ASP.NET Core from Scratch",      CategoryId = 1, InstructorId = 1, Price = 499.00m, Level = CourseLevel.Beginner,     Status = CourseStatus.Published, CreatedAt = new DateTime(2024, 1, 1), UpdatedAt = new DateTime(2024, 1, 1) },
            new Course { Id = 2, Title = "Advanced SQL Server",            CategoryId = 4, InstructorId = 2, Price = 699.00m, Level = CourseLevel.Advanced,     Status = CourseStatus.Published, CreatedAt = new DateTime(2024, 1, 1), UpdatedAt = new DateTime(2024, 1, 1) },
            new Course { Id = 3, Title = "UX Design for Developers",       CategoryId = 2, InstructorId = 3, Price = 399.00m, Level = CourseLevel.Intermediate, Status = CourseStatus.Published, CreatedAt = new DateTime(2024, 1, 1), UpdatedAt = new DateTime(2024, 1, 1) },
            new Course { Id = 4, Title = "Docker and Kubernetes",          CategoryId = 5, InstructorId = 1, Price = 799.00m, Level = CourseLevel.Advanced,     Status = CourseStatus.Draft,     CreatedAt = new DateTime(2024, 1, 1), UpdatedAt = new DateTime(2024, 1, 1) }
            ]);
        }
    }
}
