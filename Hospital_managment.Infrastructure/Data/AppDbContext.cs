using Hospital_Managment.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Hospital_Managment.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        //constructor
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options){ }
        public DbSet<PatientEntity> Patient { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();
            modelBuilder.Entity<RefreshToken>()
                .HasIndex(r => r.TokenAt);
        }
    }
}
