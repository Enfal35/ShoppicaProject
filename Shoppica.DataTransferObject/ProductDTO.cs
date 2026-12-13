using System;
using System.Collections.Generic;

namespace Shoppica.DataTransferObject;

public partial class ProductDTO
{
	public int Id { get; set; }

	public string? UrunAd { get; set; }

	public decimal? Fiyat { get; set; }

	public decimal? IndFiyat { get; set; }

	public int? StokAdet { get; set; }

	public int? KategoriNo { get; set; }

	public int? MarkaNo { get; set; }

	public DateTime? EklenmeTarih { get; set; }

	public string? Resim { get; set; }

	public int? ResimAdet { get; set; }

	public string? Aciklama { get; set; }

	public bool? IndirimliMi { get; set; }
	public BrandDTO Marka { get; set; }
	public CategoryDTO Kategori { get; set; }
	public IEnumerable<ProductImageDTO>? UrunGorselleri { get; set; }

}
