using jwt_ef_webapi.Models;
using Microsoft.EntityFrameworkCore;

namespace jwt_ef_webapi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Usuarios> Usuarios { get; set; }
    }
}
