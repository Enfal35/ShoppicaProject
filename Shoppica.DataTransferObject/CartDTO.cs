using System;
using System.Collections.Generic;

namespace Shoppica.DataTransferObject;

public partial class CartDTO
{
    public int Id { get; set; }

    public int? UrunNo { get; set; }

    public int? Adet { get; set; }
    public ProductDTO? Urun { get; set; }

}
