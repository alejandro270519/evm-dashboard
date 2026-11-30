using Microsoft.EntityFrameworkCore;
using EVMBackend.Models;

namespace EVMBackend.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Project> Projects { get; set; }
        public DbSet<Activity> Activities { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Project>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(255);
                entity.Property(e => e.BAC).HasPrecision(18, 2);
                entity.HasMany(e => e.Activities)
                    .WithOne(a => a.Project)
                    .HasForeignKey(a => a.ProjectId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Activity>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(255);
                entity.Property(e => e.BAC).HasPrecision(18, 2);
                entity.Property(e => e.PlannedProgress).HasPrecision(5, 2);
                entity.Property(e => e.ActualProgress).HasPrecision(5, 2);
                entity.Property(e => e.ActualCost).HasPrecision(18, 2);
            });
        }
    }
}
