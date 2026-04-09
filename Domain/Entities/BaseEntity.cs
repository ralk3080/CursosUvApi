namespace Domain.Entities
{
    //BaseEntity - clase base para todas las entidades del dominio
    public abstract class BaseEntity
    {
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        //soft delete: nunca borramos fisicamente de la BD
        public bool IsDeleted { get; set; }

    }
}
