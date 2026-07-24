using Authentication.Entities;
using Microsoft.EntityFrameworkCore;

namespace Authentication.Data
{
    public class MyDbContext : DbContext
    {
        public MyDbContext(DbContextOptions<MyDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Student> Students { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User configuration
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.UserName).IsRequired().HasMaxLength(50);
                entity.Property(e => e.HashPassword).IsRequired();
                entity.Property(e => e.Role).HasConversion<int>();
                entity.HasIndex(e => e.UserName).IsUnique();
            });

            // Student configuration (without UserId relationship)
            modelBuilder.Entity<Student>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(150);
                entity.HasIndex(e => e.Email).IsUnique();
                entity.Property(e => e.Course).IsRequired().HasMaxLength(100);
                entity.Property(e => e.CreatedDate).HasDefaultValueSql("GETUTCDATE()");
                entity.Property(e => e.CreatedBy).HasMaxLength(50);
                entity.Property(e => e.UpdatedBy).HasMaxLength(50);
                entity.Property(e => e.DeletedBy).HasMaxLength(50);

                // ❌ REMOVE: No relationship with User table
                // entity.HasOne(e => e.User)
                //     .WithMany()
                //     .HasForeignKey(e => e.UserId)
                //     .OnDelete(DeleteBehavior.SetNull);
            });
        }
    }
}