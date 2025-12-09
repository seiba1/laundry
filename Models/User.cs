using System;
using System.Collections.Generic;

namespace laundry.Models;

public partial class User
{
    public int IdUser { get; set; }

    public string? NamaLengkap { get; set; }

    public string? Username { get; set; }

    public string? Password { get; set; }

    public string? NoTelepon { get; set; }

    public string Role { get; set; } = null!;
}
