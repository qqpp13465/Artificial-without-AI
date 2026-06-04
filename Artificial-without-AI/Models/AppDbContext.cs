using Microsoft.EntityFrameworkCore;

namespace Artificial_without_AI.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<User> Users { get; set; }
        public DbSet<Log> Logs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasIndex(u => u.Username).IsUnique();
                entity.HasIndex(u => u.Email).IsUnique().HasFilter("[Email] != ''");
                entity.HasIndex(u => u.Phone).IsUnique().HasFilter("[Phone] != ''");
            });
        }
    }
}
