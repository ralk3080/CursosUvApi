namespace Persistence.Context
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        :DbContext(options)
    {
        public DbSet<Category> Category => Set<Category>();
        public DbSet<Instructor> Instructor => Set<Instructor>();
        public DbSet<Course> Courses => Set<Course>();
        public DbSet<Module> Modules => Set<Module>();
        public DbSet<Lesson> Lessons=> Set<Lesson>();
        public DbSet<Student> Students=> Set<Student>();
        public DbSet<Inscription> Inscriptions=> Set<Inscription>();
        public DbSet<Progress> Progresses=> Set<Progress>();
        public DbSet<Review> Reviews=> Set<Review>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

            modelBuilder.Entity<Category>().HasQueryFilter(c => !c.IsDeleted);
            modelBuilder.Entity<Student>().HasQueryFilter(c => !c.IsDeleted);
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var ahora = DateTime.UtcNow;

            foreach(var entry in ChangeTracker.Entries<BaseEntity>())
            {
                switch (entry.State)
                {
                    case EntityState.Added:
                        entry.Entity.CreatedAt = ahora;
                        entry.Entity.UpdatedAt = ahora;
                        break;
                    case EntityState.Modified:
                        entry.Entity.UpdatedAt = ahora;
                        break;
                    case EntityState.Deleted:
                        entry.State = EntityState.Modified;
                        entry.Entity.IsDeleted = true;
                        entry.Entity.UpdatedAt = ahora;
                        break;

                }
            }

            return base.SaveChangesAsync(cancellationToken);
        }

    }
}
