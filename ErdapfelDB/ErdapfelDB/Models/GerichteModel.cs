using Microsoft.EntityFrameworkCore;

namespace ErdapfelDB.Models
{
    public class GerichteContext : DbContext
    {
        public GerichteContext(DbContextOptions<GerichteContext> options)
            : base(options)
        { }
   
        public int Id { get; set; }
        public string Name { get; set; }
        public DbSet<Rezept> Rezepte { get; set; }
    }

    public class Rezept
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
}