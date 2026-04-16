using API.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ProjectManagementSystemAPI.Infrastructure.Persistence
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Project> Projects { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //User config
            modelBuilder.Entity<User>()
                        .HasKey(u => u.Id);

            modelBuilder.Entity<User>()
                        .Property(u => u.FirstName)
                        .IsRequired()
                        .HasMaxLength(50);

            modelBuilder.Entity<User>()
                        .Property(u => u.LastName)
                        .IsRequired()
                        .HasMaxLength(50);

            modelBuilder.Entity<User>()
                        .Property(u => u.DateOfBirth)
                        .IsRequired()
                        .HasMaxLength(50);

            modelBuilder.Entity<User>()
                        .Property(u => u.Address)
                        .IsRequired()
                        .HasMaxLength(50);

            modelBuilder.Entity<User>()
                        .Property(u => u.Position)
                        .IsRequired()
                        .HasMaxLength(50);

            //Project config
            modelBuilder.Entity<Project>()
                      .HasKey(u => u.Id);

            modelBuilder.Entity<Project>()
                        .Property(u => u.Name)
                        .IsRequired()
                        .HasMaxLength(50);

            modelBuilder.Entity<Project>()
                        .Property(u => u.Description)
                        .IsRequired()
                        .HasMaxLength(50);

            modelBuilder.Entity<Project>()
                        .Property(u => u.StartDate)
                        .IsRequired()
                        .HasMaxLength(50);

            modelBuilder.Entity<Project>()
                        .Property(u => u.EndDate)
                        .IsRequired()
                        .HasMaxLength(50);

            //UserProjectRole config
            modelBuilder.Entity<UserProjectRole>(entity =>
            {
                entity.HasKey(ur => new { ur.UserId, ur.ProjectId });

                entity.HasOne(ur => ur.User)
                      .WithMany(u => u.UserProjectRoles)
                      .HasForeignKey(u => u.UserId);

                entity.HasOne(ur => ur.Project)
                      .WithMany(p => p.UserProjectRoles)
                      .HasForeignKey(u => u.ProjectId);
            });
        }
    }
}
