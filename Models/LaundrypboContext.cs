using Microsoft.EntityFrameworkCore;
using laundry.Models;

namespace laundry.Models // Pastikan namespace-nya ini
{
    public partial class LaundrypboContext : DbContext
    {
        public LaundrypboContext()
        {
        }

        public LaundrypboContext(DbContextOptions<LaundrypboContext> options)
            : base(options)
        {
        }

        // --- DAFTAR TABEL YANG DIGUNAKAN ---
        public virtual DbSet<User> Users { get; set; }
        public virtual DbSet<Pelanggan> Pelanggans { get; set; }
        public virtual DbSet<Layanan> Layanans { get; set; }
        public virtual DbSet<Transaksi> Transaksis { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // Sesuaikan setting server Anda jika perlu
                optionsBuilder.UseMySql("server=localhost;database=laundrypbo;user=root",
                    Microsoft.EntityFrameworkCore.ServerVersion.Parse("11.6.2-mariadb"));
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder
                .UseCollation("utf8mb4_uca1400_ai_ci")
                .HasCharSet("utf8mb4");

            // --- MAPPING TABEL USER ---
            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("user");
                entity.HasKey(e => e.IdUser).HasName("PRIMARY");

                entity.Property(e => e.IdUser).HasColumnName("id_user").HasColumnType("int(11)");
                entity.Property(e => e.NamaLengkap).HasColumnName("nama_lengkap").HasMaxLength(50);
                entity.Property(e => e.Username).HasColumnName("username").HasMaxLength(20);
                entity.Property(e => e.Password).HasColumnName("password").HasMaxLength(50);
                entity.Property(e => e.NoTelepon).HasColumnName("no_telepon").HasMaxLength(13);
                entity.Property(e => e.Role).HasColumnName("role").HasColumnType("enum('karyawan','admin')").HasDefaultValueSql("'karyawan'");
            });

            // --- MAPPING TABEL PELANGGAN ---
            modelBuilder.Entity<Pelanggan>(entity =>
            {
                entity.ToTable("pelanggan");
                entity.HasKey(e => e.Id).HasName("PRIMARY");

                // Mapping kolom C# -> Database
                entity.Property(e => e.Id).HasColumnName("id_pelanggan").HasMaxLength(7);
                entity.Property(e => e.Nama).HasColumnName("nama_pel").HasMaxLength(50);
                entity.Property(e => e.Alamat).HasColumnName("alamat_pel").HasMaxLength(100);
                entity.Property(e => e.NoHp).HasColumnName("no_telp").HasMaxLength(15);
            });

            // --- MAPPING TABEL LAYANAN ---
            modelBuilder.Entity<Layanan>(entity =>
            {
                entity.ToTable("layanan");
                entity.HasKey(e => e.Id).HasName("PRIMARY");

                entity.Property(e => e.Id).HasColumnName("id_layanan").HasMaxLength(5);
                // Perhatikan underscore di database Anda:
                entity.Property(e => e.NamaLayanan).HasColumnName("nama_layanan_").HasMaxLength(50);
                entity.Property(e => e.Harga).HasColumnName("harga_per_kg_").HasPrecision(12, 2);
            });

            // --- MAPPING TABEL TRANSAKSI ---
            modelBuilder.Entity<Transaksi>(entity =>
            {
                entity.ToTable("transaksi");
                entity.HasKey(e => e.Id).HasName("PRIMARY");

                entity.Property(e => e.Id).HasColumnName("id_transaksi");
                entity.Property(e => e.PelangganId).HasColumnName("id_pelanggan");
                entity.Property(e => e.LayananId).HasColumnName("id_layanan");
                entity.Property(e => e.Berat).HasColumnName("berat");

                // Sesuaikan nama kolom jika Anda pakai huruf besar/kecil di SQL
                entity.Property(e => e.TotalHarga).HasColumnName("TotalHarga").HasPrecision(18, 2);
                entity.Property(e => e.TanggalMasuk).HasColumnName("TanggalMasuk");
                entity.Property(e => e.Status).HasColumnName("Status").HasMaxLength(50);

                // Relasi (Foreign Key)
                entity.HasOne(d => d.Pelanggan)
                      .WithMany() // Satu pelanggan bisa banyak transaksi
                      .HasForeignKey(d => d.PelangganId)
                      .HasConstraintName("FK_Transaksi_Pelanggan")
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(d => d.Layanan)
                      .WithMany() // Satu layanan bisa banyak transaksi
                      .HasForeignKey(d => d.LayananId)
                      .HasConstraintName("FK_Transaksi_Layanan")
                      .OnDelete(DeleteBehavior.Cascade);
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}