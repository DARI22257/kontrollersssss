using System;
using System.Collections.Generic;

namespace kontrollersssss.db;

public partial class User
{
    public int Id { get; set; }

    public string Email { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string Firstname { get; set; } = null!;

    public string Lastname { get; set; } = null!;

    public DateOnly Dateofbirthday { get; set; }

    public string Phone { get; set; } = null!;

    public string Info { get; set; } = null!;

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
