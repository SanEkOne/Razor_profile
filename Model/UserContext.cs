using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace WebApplication1.Model
{
    public class UserContext : DbContext
    {
        public DbSet<User> Users { get; set; }

        public UserContext(DbContextOptions<UserContext> options)
           : base(options)
        {
            if (Database.EnsureCreated())
            {
                SaveChanges();
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    Name = "new",
                    Surname = "user",
                    Age = 20,
                    Email = "test@gmail.com",
                    PhoneNumber = 123456789,
                    ShortBio = "Bio"
                }
            );
        }

    }
}
