using System;
using System.Collections.Generic;

namespace ChudoShoesApp.Models;

public partial class Size
{
    public int Id { get; set; }

    public decimal? Value { get; set; }

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    public virtual ICollection<StockItem> StockItems { get; set; } = new List<StockItem>();
}
