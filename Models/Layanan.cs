using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace laundry.Models
{
    [Table("layanan")]
    public class Layanan
    {
        [Key]
        [Column("id_layanan")] // Sesuai SQL: varchar(5)
        public string Id { get; set; }

        [Column("nama_layanan_")] // Perhatikan underscore di belakang sesuai SQL Anda
        public string NamaLayanan { get; set; }

        [Column("harga_per_kg_")] // Perhatikan underscore di belakang
        public decimal Harga { get; set; }

        // Kolom 'Satuan' saya hapus karena tidak ada di tabel database Anda
    }
}