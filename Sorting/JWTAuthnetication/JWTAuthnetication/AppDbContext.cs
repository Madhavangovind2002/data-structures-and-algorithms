using JWTAuthentication.Model;
using JWTAuthnetication.Model;
using Microsoft.EntityFrameworkCore;

namespace JWTAuthnetication
{
    public class AppDbContext : DbContext
    {
        public AppDbContext() { }

        public DbSet<User> Users { get; set; }
        public DbSet<CustomerHealthData> CustomerHealthDatas { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> dbContextOptions) : base(dbContextOptions)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<User>().HasKey(u => u.Email);
            modelBuilder.Entity<User>().Property(u => u.Name).IsRequired();
            modelBuilder.Entity<User>().Property(u => u.Password).IsRequired();
            modelBuilder.Entity<CustomerHealthData>().HasKey(u => u.Id);
            modelBuilder.Entity<CustomerHealthData>().Property(u => u.Name).IsRequired();
            modelBuilder.Entity<CustomerHealthData>().Property(u => u.Age).IsRequired();
            modelBuilder.Entity<CustomerHealthData>().Property(u => u.HeartRate).IsRequired();
        }
    }
}
