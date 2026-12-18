using System;
using System.Collections.Generic;

namespace ChudoShoesApp.Models;

public partial class OrderItem
{
    public int Id { get; set; }

    public int? IdOrder { get; set; }

    public int? IdProduct { get; set; }

    public int? IdSize { get; set; }

    public int? Quantity { get; set; }

    public int? Price { get; set; }

    public virtual Order? IdOrderNavigation { get; set; }

    public virtual Product? IdProductNavigation { get; set; }

    public virtual Size? IdSizeNavigation { get; set; }
}
