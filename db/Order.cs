using System;
using System.Collections.Generic;

namespace kontrollersssss.db;

public partial class Order
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public string House { get; set; } = null!;

    public string Street { get; set; } = null!;

    public string City { get; set; } = null!;

    public string PostalCode { get; set; } = null!;

    public string PaymentMethod { get; set; } = null!;

    public virtual ICollection<Kross> Krosses { get; set; } = new List<Kross>();

    public virtual User User { get; set; } = null!;
}
