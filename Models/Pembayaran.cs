using System;
using System.Collections.Generic;

namespace laundry.Models;

public partial class Pembayaran
{
    public int IdPembayaran { get; set; }

    public int IdPesanan { get; set; }

    public DateOnly? TanggalBayar { get; set; }

    public decimal? JumlahBayar { get; set; }

    public string? StatusBayar { get; set; }

    public virtual Pesanan IdPesananNavigation { get; set; } = null!;
}
