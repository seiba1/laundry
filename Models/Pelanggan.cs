using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace laundry.Models
{
    [Table("pelanggan")] // Nama tabel kecil sesuai SQL
    public class Pelanggan
    {
        [Key]
        [Column("id_pelanggan")] // Sesuai SQL: varchar(7)
        public string Id { get; set; }

        [Column("nama_pel")] // Sesuai SQL
        public string Nama { get; set; }

        [Column("alamat_pel")] // Sesuai SQL
        public string Alamat { get; set; }

        [Column("no_telp")] // Sesuai SQL
        public string NoHp { get; set; }
    }
}