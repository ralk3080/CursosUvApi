namespace Domain.Entities
{
    public class Category : BaseEntity
    {
        public required string  Name { get; set; }
        public string? Description { get; set; }
        public bool Active { get; set; } = true;
        // ✅ Navigation property — colección, no List
        public ICollection<Course> Courses{ get; set; } = [];
    }
}
