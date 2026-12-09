using Microsoft.EntityFrameworkCore;
using mywebapp.Models;

namespace mywebapp.Data
{ 
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<User> Users { get; set; }
    }
}
