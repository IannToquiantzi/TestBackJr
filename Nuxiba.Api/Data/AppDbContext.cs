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

        public DbSet<Login> CcLogLogin { get; set; }
        public DbSet<User> CcUsers { get; set; }
        public DbSet<Area> CcRIACat_Areas { get; set; }
    }
}