using System;
using System.Collections.Generic;

namespace ChudoShoesApp.Models;

public partial class Order
{
    public int Id { get; set; }

    public DateOnly? Date { get; set; }

    public int? IdUser { get; set; }

    public virtual User? IdUserNavigation { get; set; }

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
