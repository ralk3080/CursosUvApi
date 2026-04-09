using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Persistence.Configurations
{
    public class InstructorConfiguration : IEntityTypeConfiguration<Instructor>
    {
        public void Configure(EntityTypeBuilder<Instructor> builder)
        {
            builder.ToTable("Instructors");

            builder.Property(i => i.FirstName).IsRequired().HasMaxLength(100);
            builder.Property(i => i.LastName).IsRequired().HasMaxLength(100);
            builder.Property(i => i.Email).IsRequired().HasMaxLength(200);
            builder.Property(i => i.Bio).HasMaxLength(1000);

            // Unique index on Email
            builder.HasIndex(i => i.Email).IsUnique();

            builder.HasData(
            [
                new Instructor { Id = 1, FirstName = "Ana",    LastName = "García",   Email = "ana.garcia@cursosUV.com",    Bio = "Expert in .NET and software architecture", Active = true, CreatedAt = new DateTime(2024, 1, 1), UpdatedAt = new DateTime(2024, 1, 1) },
            new Instructor { Id = 2, FirstName = "Carlos", LastName = "López",    Email = "carlos.lopez@cursosUV.com",  Bio = "Specialist in databases and SQL Server",     Active = true, CreatedAt = new DateTime(2024, 1, 1), UpdatedAt = new DateTime(2024, 1, 1) },
            new Instructor { Id = 3, FirstName = "María",  LastName = "Martínez", Email = "maria.martinez@cursosUV.com", Bio = "UX designer with 10 years of experience",    Active = true, CreatedAt = new DateTime(2024, 1, 1), UpdatedAt = new DateTime(2024, 1, 1) }
            ]);
        }
    }
}
