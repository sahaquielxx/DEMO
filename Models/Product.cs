using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;

namespace ChudoShoesApp.Models;

public partial class Product
{
    public int Id { get; set; }

    public int? IdCategory { get; set; }

    public int? IdSubcategory { get; set; }

    public string? Photo { get; set; }

    public string? Name { get; set; }

    public int? IdProducer { get; set; }

    public string? Description { get; set; }

    public string? Structure { get; set; }

    public int? Price { get; set; }

    public string StockStatus => StockItems.Sum(s => s.Quantity) > 5 ? "Много" : "Мало";

    public string PhotoPath => string.IsNullOrEmpty(Photo) ? "/Res/picture.png" : Photo;

    public string BackgroundColor => StockItems.Sum(s => s.Quantity) <= 3 ? "#FFCCCC" : "#D2F6E7";

    public virtual Category? IdCategoryNavigation { get; set; }

    public virtual Producer? IdProducerNavigation { get; set; }

    public virtual Subcategory? IdSubcategoryNavigation { get; set; }

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    public virtual ICollection<StockItem> StockItems { get; set; } = new List<StockItem>();

}
