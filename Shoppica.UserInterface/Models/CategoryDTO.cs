using System;
using System.Collections.Generic;

namespace Shoppica.UserInterface;

public partial class CategoryDTO
{
	public int Id { get; set; }

	public string? KategoriAd { get; set; }

	public int? UstKategoriNo { get; set; }
	public IEnumerable<CategoryDTO>? AltKategoriler { get; set; }

}
