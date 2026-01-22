using Microsoft.EntityFrameworkCore;
using Nuxiba.Api.Models;

namespace Nuxiba.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Login> Logins { get; set; }
        public DbSet<User> Users { get; set; }
    }
}