using Microsoft.EntityFrameworkCore;
using BukuTamu.Models;

namespace BukuTamu.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<BukuTamuEntry> BukuTamus { get; set; }
    }
}