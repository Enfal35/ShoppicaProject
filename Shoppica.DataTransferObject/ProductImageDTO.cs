using System;
using System.Collections.Generic;

namespace Shoppica.DataTransferObject;

public partial class ProductImageDTO
{
	public int Id { get; set; }

	public string? Resim { get; set; }

	public int UrunId { get; set; }

}
