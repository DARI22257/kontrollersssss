using System;
using System.Collections.Generic;

namespace kontrollersssss.db;

public partial class Kross
{
    public int Id { get; set; }

    public int? Idtovar { get; set; }

    public int? IdOrders { get; set; }

    public int? Count { get; set; }

    public virtual Order? IdOrdersNavigation { get; set; }

    public virtual Tovar? IdtovarNavigation { get; set; }
}
