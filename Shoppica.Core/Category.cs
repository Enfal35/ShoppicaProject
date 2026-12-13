using System;
using System.Collections.Generic;

namespace Shoppica.Core;

public partial class Category
{
    public int Id { get; set; }

    public string? CategoryName { get; set; }

    public int? TopId { get; set; }

    public virtual ICollection<Category> InverseTop { get; set; } = new List<Category>();

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();

    public virtual Category? Top { get; set; }
}
