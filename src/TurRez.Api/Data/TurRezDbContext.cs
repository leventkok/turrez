using Microsoft.EntityFrameworkCore;
using TurRez.Api.Models;

namespace TurRez.Api.Data
{
    public class TurRezDbContext : DbContext
    {

        public TurRezDbContext(DbContextOptions<TurRezDbContext> options)
            : base(options) { }

        public DbSet<Otel> Oteller => Set<Otel>();


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Otel>()
                .Property(o => o.GecelikFiyat)
                .HasPrecision(18, 2);
        }


    }
}
