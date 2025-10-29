using System;
using System.Collections.Generic;

namespace kontrollersssss.db;

public partial class Tovar
{
    public int Id { get; set; }

    public string Tittle { get; set; } = null!;

    public decimal Price { get; set; }

    public virtual ICollection<Kross> Krosses { get; set; } = new List<Kross>();
}
