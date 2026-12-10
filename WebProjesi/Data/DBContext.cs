using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WebProjesi.Models;

namespace WebProjesi.Data
{
    public class DBContext : IdentityDbContext<Kullanici>
    {
        public DBContext(DbContextOptions<DBContext> options) : base(options)
        {
        }
        public DbSet<Klinik> Klinikler { get; set; }
        public DbSet<Hizmet> Hizmetler { get; set; }
        public DbSet<Veteriner> Veterinerler { get; set; }
        public DbSet<VeterinerHizmet> VeterinerHizmetler { get; set; }
        public DbSet<VeterinerMusaitMi> VeterinerMusaitlikler { get; set; }
        public DbSet<EvcilHayvan> EvcilHayvanlar { get; set; }
        public DbSet<AsiKaydi> AsiKayitlari { get; set; }
        public DbSet<Randevu> Randevular { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Ara tablo için ikili anahtar tanımı
            builder.Entity<VeterinerHizmet>()
                .HasKey(vh => new { vh.VeterinerId, vh.HizmetId });

            // SQL Server'da tablo silme çakışmalarını tek seferde önler
            foreach (var iliski in builder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
            {
                iliski.DeleteBehavior = DeleteBehavior.Restrict;
            }
        }
    }
}
