using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configurations
{
    public class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.ToTable("Categorias");

            builder.HasKey(c => c.Id);

            builder.Property(c => c.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(c => c.Description)
                .HasMaxLength(500);

            // ✅ Seed data con HasData
            builder.HasData(
            [
                new Category { Id = 1, Name = "Programación",   Description = "Cursos de desarrollo de software", Active = true, CreatedAt = new DateTime(2024, 1, 1), UpdatedAt = new DateTime(2024, 1, 1) },
            new Category { Id = 2, Name = "Diseño",         Description = "Cursos de diseño gráfico y UX",     Active = true, CreatedAt = new DateTime(2024, 1, 1), UpdatedAt = new DateTime(2024, 1, 1) },
            new Category { Id = 3, Name = "Marketing",      Description = "Cursos de marketing digital",       Active = true, CreatedAt = new DateTime(2024, 1, 1), UpdatedAt = new DateTime(2024, 1, 1) },
            new Category { Id = 4, Name = "Bases de Datos", Description = "SQL, NoSQL y modelado de datos",    Active = true, CreatedAt = new DateTime(2024, 1, 1), UpdatedAt = new DateTime(2024, 1, 1) },
            new Category { Id = 5, Name = "DevOps",         Description = "CI/CD, Docker, Kubernetes",         Active = true, CreatedAt = new DateTime(2024, 1, 1), UpdatedAt = new DateTime(2024, 1, 1) }
            ]);
        }
    }
}
