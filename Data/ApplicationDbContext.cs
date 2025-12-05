using Microsoft.EntityFrameworkCore;
using LMS.Entities;

namespace LMS.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<UserEntity> Users { get; set; }
        public DbSet<CourseEntity> Courses { get; set; }
        public DbSet<EnrollmentEntity> Enrollments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configure User entity
            modelBuilder.Entity<UserEntity>(entity =>
            {
                entity.HasKey(u => u.Id);  // Primary key
                entity.Property(u => u.Name).IsRequired().HasMaxLength(100);
                entity.Property(u => u.Email).IsRequired().HasMaxLength(100);
                entity.HasIndex(u => u.Email).IsUnique();
            });

            // Configure Course entity
            modelBuilder.Entity<CourseEntity>(entity =>
            {
                entity.HasKey(c => c.Id);  // Primary key
                entity.Property(c => c.Title).IsRequired().HasMaxLength(200);
                entity.Property(c => c.Description).HasMaxLength(1000);
                entity.Property(c => c.IsActive).HasDefaultValue(true);
            });

            // Configure Enrollment entity
            modelBuilder.Entity<EnrollmentEntity>(entity =>
            {
                entity.HasKey(e => e.Id);    // Primary key
                entity.Property(e => e.Status)
                      .IsRequired()
                      .HasConversion<string>()
                      .HasMaxLength(20);
                
                entity.Property(e => e.EnrolledDate).HasDefaultValueSql("CURRENT_TIMESTAMP");

                // Configure relationships
                entity.HasOne(e => e.User)
                      .WithMany(u => u.Enrollments)
                      .HasForeignKey(e => e.UserId);
                    //   .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Course)
                      .WithMany(c => c.Enrollments)
                      .HasForeignKey(e => e.CourseId);
                    //   .OnDelete(DeleteBehavior.Cascade);

                // Unique constraint to prevent duplicate enrollments
                entity.HasIndex(e => new { e.UserId, e.CourseId }).IsUnique();
            });
        }
    }
}