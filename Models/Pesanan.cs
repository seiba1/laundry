using System;
using System.Collections.Generic;

namespace laundry.Models;

public partial class Pesanan
{
    public int IdPesanan { get; set; }

    public string? IdPelanggan { get; set; }

    public DateOnly? TanggalPesan { get; set; }

    public DateOnly? TanggalSelesai { get; set; }

    public string? StatusPesanan { get; set; }

    public decimal? TotalHarga { get; set; }

    public virtual ICollection<DetailPesanan> DetailPesanans { get; set; } = new List<DetailPesanan>();

    public virtual Pelanggan? IdPelangganNavigation { get; set; }

    public virtual ICollection<Pembayaran> Pembayarans { get; set; } = new List<Pembayaran>();
}
