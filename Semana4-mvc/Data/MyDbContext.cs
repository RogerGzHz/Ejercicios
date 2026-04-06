using Microsoft.EntityFrameworkCore;
using Semana4_mvc.Models;

namespace Semana4_mvc.Data
{
    public class MyDbContext : DbContext
    {
        public MyDbContext(DbContextOptions<MyDbContext> options) : base(options) { }

        public DbSet<Product> Products { get; set; }
    }
}
