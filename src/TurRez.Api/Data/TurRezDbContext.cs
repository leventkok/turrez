using Microsoft.EntityFrameworkCore;
using TurRez.Application.DTOs;
using TurRez.Application.Interfaces;
using TurRez.Domain.Entities;
namespace TurRez.Api.Data
{
    public class TurRezDbContext : DbContext
    {

        public TurRezDbContext(DbContextOptions<TurRezDbContext> options)
            : base(options) { }

        public DbSet<Otel> Oteller => Set<Otel>();

        public DbSet<OdaTipi> OdaTipleri => Set<OdaTipi>();

        public DbSet<SezonFiyati> SezonFiyatlari => Set<SezonFiyati>();

        public DbSet<Rezervasyon> Rezervasyonlar => Set<Rezervasyon>();


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Otel>()
                .Property(o => o.GecelikFiyat)
                .HasPrecision(18, 2);


            modelBuilder.Entity<SezonFiyati>()
                .Property(s => s.GecelikFiyat)
                .HasPrecision(18, 2);


            modelBuilder.Entity<Rezervasyon>()
                .HasOne(s => s.OdaTipi)
                .WithMany(m => m.Rezervasyonlar)
                .HasForeignKey(s => s.OdaTipiId)
                .OnDelete(DeleteBehavior.Restrict);



            // ---------- SEED DATA ----------

            modelBuilder.Entity<Otel>().HasData(
                new Otel { Id = 1, Ad = "Rixos", Sehir = "Antalya", Yildiz = 5, GecelikFiyat = 25000 },
                new Otel { Id = 2, Ad = "Kremlin Palace", Sehir = "Antalya", Yildiz = 5, GecelikFiyat = 20000 },
                new Otel { Id = 3, Ad = "Hillside", Sehir = "Muğla", Yildiz = 4, GecelikFiyat = 15000 }
            );

            modelBuilder.Entity<OdaTipi>().HasData(
                new OdaTipi { Id = 1, Ad = "Standart Oda", Kapasite = 2, OtelId = 1 },
                new OdaTipi { Id = 2, Ad = "Deluxe Oda", Kapasite = 3, OtelId = 1 },
                new OdaTipi { Id = 3, Ad = "Aile Suiti", Kapasite = 5, OtelId = 1 },
                new OdaTipi { Id = 4, Ad = "Standart Oda", Kapasite = 2, OtelId = 2 },
                new OdaTipi { Id = 5, Ad = "Deluxe Oda", Kapasite = 3, OtelId = 2 },
                new OdaTipi { Id = 6, Ad = "Standart Oda", Kapasite = 2, OtelId = 3 }
            );

            var dusukBaslangic = new DateOnly(2026, 11, 1);
            var dusukBitis = new DateOnly(2027, 5, 31);
            var yuksekBaslangic = new DateOnly(2027, 6, 1);
            var yuksekBitis = new DateOnly(2027, 9, 30);

            modelBuilder.Entity<SezonFiyati>().HasData(
                // Rixos - Standart
                new SezonFiyati { Id = 1, OdaTipiId = 1, Baslangic = dusukBaslangic, Bitis = dusukBitis, GecelikFiyat = 12000 },
                new SezonFiyati { Id = 2, OdaTipiId = 1, Baslangic = yuksekBaslangic, Bitis = yuksekBitis, GecelikFiyat = 25000 },
                // Rixos - Deluxe
                new SezonFiyati { Id = 3, OdaTipiId = 2, Baslangic = dusukBaslangic, Bitis = dusukBitis, GecelikFiyat = 18000 },
                new SezonFiyati { Id = 4, OdaTipiId = 2, Baslangic = yuksekBaslangic, Bitis = yuksekBitis, GecelikFiyat = 35000 },
                // Rixos - Aile Suiti
                new SezonFiyati { Id = 5, OdaTipiId = 3, Baslangic = dusukBaslangic, Bitis = dusukBitis, GecelikFiyat = 28000 },
                new SezonFiyati { Id = 6, OdaTipiId = 3, Baslangic = yuksekBaslangic, Bitis = yuksekBitis, GecelikFiyat = 52000 },
                // Kremlin - Standart
                new SezonFiyati { Id = 7, OdaTipiId = 4, Baslangic = dusukBaslangic, Bitis = dusukBitis, GecelikFiyat = 10000 },
                new SezonFiyati { Id = 8, OdaTipiId = 4, Baslangic = yuksekBaslangic, Bitis = yuksekBitis, GecelikFiyat = 20000 },
                // Kremlin - Deluxe
                new SezonFiyati { Id = 9, OdaTipiId = 5, Baslangic = dusukBaslangic, Bitis = dusukBitis, GecelikFiyat = 15000 },
                new SezonFiyati { Id = 10, OdaTipiId = 5, Baslangic = yuksekBaslangic, Bitis = yuksekBitis, GecelikFiyat = 30000 },
                // Hillside - Standart
                new SezonFiyati { Id = 11, OdaTipiId = 6, Baslangic = dusukBaslangic, Bitis = dusukBitis, GecelikFiyat = 8000 },
                new SezonFiyati { Id = 12, OdaTipiId = 6, Baslangic = yuksekBaslangic, Bitis = yuksekBitis, GecelikFiyat = 15000 }
            );



            modelBuilder.Entity<Rezervasyon>().HasData(
            
                new Rezervasyon { Id = 1, GirisTarihi = new DateOnly(2027, 7, 10), CikisTarihi = new DateOnly(2027, 7, 15), KisiSayisi = 2, OdaTipiId = 1 },
                new Rezervasyon { Id = 2, GirisTarihi = new DateOnly(2027, 7, 1), CikisTarihi = new DateOnly(2027, 7, 5), KisiSayisi = 3, OdaTipiId = 5 },
                new Rezervasyon { Id = 3, GirisTarihi = new DateOnly(2027, 7, 15), CikisTarihi = new DateOnly(2027, 7, 20), KisiSayisi = 2, OdaTipiId = 4 }

            );



        }





    }
}
