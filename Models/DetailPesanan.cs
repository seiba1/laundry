using System;
using System.Collections.Generic;

namespace laundry.Models;

public partial class DetailPesanan
{
    public string IdDetail { get; set; } = null!;

    public int? IdPesanan { get; set; }

    public string? IdLayanan { get; set; }

    public int? BeratKg { get; set; }

    public decimal? SubTotal { get; set; }

    public virtual Layanan? IdLayananNavigation { get; set; }

    public virtual Pesanan? IdPesananNavigation { get; set; }
}
