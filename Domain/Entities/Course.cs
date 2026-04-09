using Domain.Enums;

namespace Domain.Entities
{
    public class Course : BaseEntity
    {
        public required string Title { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public CourseLevel Level { get; set; } = CourseLevel.Beginner;
            
        public CourseStatus Status { get; set; } = CourseStatus.Draft;
        public string? Tags { get; set; }
        public string? ImageUrl { get; set; }

        // FK
        public int CategoryId { get; set; }
        public int InstructorId { get; set; }

        // Resource-based authorization (Day 3)
        public string? CreatedById { get; set; }

        // Navigation properties
        public Category? Category { get; set; }
        public Instructor? Instructor { get; set; }
        public ICollection<Module> Modules { get; set; } = [];
        public ICollection<Inscription> Inscriptions{ get; set; } = [];
        public ICollection<Review> Reviews { get; set; } = [];
    }
}
