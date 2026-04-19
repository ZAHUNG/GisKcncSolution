using Microsoft.EntityFrameworkCore;
using gis_kcnc_danang_api.Models.AI; // Để nhận diện AiKnowledgeChunk

namespace gis_kcnc_danang_api.Models
{
    public class KCNCDaNangDbContext : DbContext
    {
        public KCNCDaNangDbContext(DbContextOptions<KCNCDaNangDbContext> options)
            : base(options)
        {
        }

        // Khai báo các bảng dữ liệu
        public DbSet<AiKnowledgeChunk> AiKnowledgeChunks { get; set; }
        public DbSet<Building> Buildings { get; set; }
        public DbSet<Parcel> Parcels { get; set; }
        public DbSet<Legal> Legals { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            // Kích hoạt extension vector cho PostgreSQL
            modelBuilder.HasPostgresExtension("vector");

            // 1. Định nghĩa mối quan hệ giữa Building và Parcel (Nhiều - 1)
            modelBuilder.Entity<Building>()
                .HasOne(b => b.Parcel)
                .WithMany(p => p.Buildings)
                .HasForeignKey(b => b.ParcelId);

            // 2. Định nghĩa mối quan hệ giữa Parcel và Legal (1 - 1)
            modelBuilder.Entity<Legal>()
                .HasOne(l => l.Parcel)
                .WithOne(p => p.Legal)
                .HasForeignKey<Legal>(l => l.ParcelId);
        }
    }
}