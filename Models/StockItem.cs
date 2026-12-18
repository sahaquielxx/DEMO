using System;
using System.Collections.Generic;

namespace ChudoShoesApp.Models;

public partial class StockItem
{
    public int Id { get; set; }

    public int? IdProduct { get; set; }

    public int? IdProducer { get; set; }

    public int? IdSize { get; set; }

    public int? Quantity { get; set; }

    public virtual Producer? IdProducerNavigation { get; set; }

    public virtual Product? IdProductNavigation { get; set; }

    public virtual Size? IdSizeNavigation { get; set; }
}
