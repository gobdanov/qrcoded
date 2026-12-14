using common.Models;
using Microsoft.EntityFrameworkCore;
using qrcoded.Models;

namespace qrcoded.Classes
{
    public class AppDbContext : DbContext
    {
        public string connectionString = "server=localhost;port=3306;database=qrcoded;uid=root;pwd=;";
        public AppDbContext()
        {
            Database.EnsureCreated();
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseMySql(
                    connectionString,
                    ServerVersion.AutoDetect(connectionString)
                );
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<AccessToCabinet>().
                HasOne<Cabinet>()
                .WithMany()
                .HasForeignKey(x=>x.IdCabinet);

            modelBuilder.Entity<AccessToCabinet>().
                HasOne<Users>()
                .WithMany()
                .HasForeignKey(x => x.IdUser);

            modelBuilder.Entity<Log>().
                HasOne<Users>()
                .WithMany()
                .HasForeignKey(x => x.UserId);
        }

        public DbSet<AccessToCabinet> AccessToCabinet { get; set; }
        public DbSet<Cabinet> Cabinet { get; set; }
        public DbSet<Log> Log { get; set; }
        public DbSet<Users> Users { get; set; }
    }
}
