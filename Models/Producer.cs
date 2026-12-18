using System;
using System.Collections.Generic;

namespace ChudoShoesApp.Models;

public partial class Producer
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();

    public virtual ICollection<StockItem> StockItems { get; set; } = new List<StockItem>();
}
