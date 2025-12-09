using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace laundry.Models
{
    [Table("transaksi")]
    public class Transaksi
    {
        [Key]
        [Column("id_transaksi")] // Ini INT AUTO_INCREMENT
        public int Id { get; set; }

        [Column("id_pelanggan")] // Ini VARCHAR di SQL Anda
        public string PelangganId { get; set; }

        [Column("id_layanan")] // Ini VARCHAR di SQL Anda
        public string LayananId { get; set; }

        [Column("berat")]
        public double Berat { get; set; }

        [Column("TotalHarga")] // Huruf besar sesuai SQL
        public decimal TotalHarga { get; set; }

        [Column("TanggalMasuk")] // Huruf besar sesuai SQL
        public DateTime TanggalMasuk { get; set; } = DateTime.Now;

        [Column("Status")] // Huruf besar sesuai SQL
        public string Status { get; set; } = "Baru";

        // Relasi
        [ForeignKey("PelangganId")]
        public virtual Pelanggan? Pelanggan { get; set; }

        [ForeignKey("LayananId")]
        public virtual Layanan? Layanan { get; set; }
    }
}