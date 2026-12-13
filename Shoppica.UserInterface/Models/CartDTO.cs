using System;
using System.Collections.Generic;

namespace Shoppica.UserInterface;

public partial class CartDTO
{
	public int Id { get; set; }

	public int? UrunNo { get; set; }

	public int? Adet { get; set; }
	public ProductDTO Urun { get; set; }


}
