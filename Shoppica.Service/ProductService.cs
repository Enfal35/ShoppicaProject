using Microsoft.EntityFrameworkCore;
using Shoppica.Core;
using Shoppica.DataTransferObject;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shoppica.Service
{
	public class ProductService : BaseService, IBaseService<Product, ProductDTO>
	{
		public IEnumerable<ProductDTO> GetSearchProducts(string text)
		{
			#region Contains
			//return (from p in DB.Products
			//		where p.ProductName.Contains(text)
			//		select new ProductDTO
			//		{
			//			Aciklama = p.Description,
			//			EklenmeTarih = p.CreatedDate,
			//			Fiyat = p.UnitPrice,
			//			Id = p.Id,
			//			IndFiyat = p.Discount,
			//			IndirimliMi = p.IsSpecial,
			//			KategoriNo = p.CategoryId,
			//			MarkaNo = p.BrandId,
			//			Resim = p.Image,
			//			ResimAdet = p.ImageCount,
			//			StokAdet = p.UnitInStock,
			//			UrunAd = p.ProductName,
			//		}).ToList(); 
			#endregion

			#region SQL
			//string sql = $"select * from Product where ProductName like '%{text}%'";

			//return (from p in DB.Products.FromSqlRaw(sql)
			//		select new ProductDTO
			//		{
			//			Aciklama = p.Description,
			//			EklenmeTarih = p.CreatedDate,
			//			Fiyat = p.UnitPrice,
			//			Id = p.Id,
			//			IndFiyat = p.Discount,
			//			IndirimliMi = p.IsSpecial,
			//			KategoriNo = p.CategoryId,
			//			MarkaNo = p.BrandId,
			//			Resim = p.Image,
			//			ResimAdet = p.ImageCount,
			//			StokAdet = p.UnitInStock,
			//			UrunAd = p.ProductName,
			//		}).ToList(); 
			#endregion

			#region Function
			//string sql = $"select * from dbo.fn_SearchProducts('{text}')";

			//return (from p in DB.Products.FromSqlRaw(sql)
			//		select new ProductDTO
			//		{
			//			Aciklama = p.Description,
			//			EklenmeTarih = p.CreatedDate,
			//			Fiyat = p.UnitPrice,
			//			Id = p.Id,
			//			IndFiyat = p.Discount,
			//			IndirimliMi = p.IsSpecial,
			//			KategoriNo = p.CategoryId,
			//			MarkaNo = p.BrandId,
			//			Resim = p.Image,
			//			ResimAdet = p.ImageCount,
			//			StokAdet = p.UnitInStock,
			//			UrunAd = p.ProductName,
			//		}).ToList(); 
			#endregion

			#region Stored Procedure

			string sql = $"exec sp_SearchProducts '{text}'";

			return (from p in DB.Products.FromSqlRaw(sql).AsEnumerable()
					select new ProductDTO
					{
						Aciklama = p.Description,
						EklenmeTarih = p.CreatedDate,
						Fiyat = p.UnitPrice,
						Id = p.Id,
						IndFiyat = p.Discount,
						IndirimliMi = p.IsSpecial,
						KategoriNo = p.CategoryId,
						MarkaNo = p.BrandId,
						Resim = p.Image,
						ResimAdet = p.ImageCount,
						StokAdet = p.UnitInStock,
						UrunAd = p.ProductName,
					}).ToList(); 
			#endregion
		}
		public IEnumerable<ProductDTO> GetSameCategoryProducts(int id)
		{
			var product = DB.Products.Find(id);
			return (from p in DB.Products
					join c in DB.Categories on p.CategoryId equals c.Id
					join b in DB.Brands on p.BrandId equals b.Id
					where p.Id != id && p.CategoryId == product.CategoryId
					select new ProductDTO
					{
						Aciklama = p.Description,
						EklenmeTarih = p.CreatedDate,
						Fiyat = p.UnitPrice,
						Id = p.Id,
						IndFiyat = p.Discount,
						IndirimliMi = p.IsSpecial,
						KategoriNo = p.CategoryId,
						MarkaNo = p.BrandId,
						Resim = p.Image,
						ResimAdet = p.ImageCount,
						StokAdet = p.UnitInStock,
						UrunAd = p.ProductName,
						Marka = new BrandDTO { Id = b.Id, MarkaAd = b.BrandName },
						Kategori = new CategoryDTO { Id = c.Id, KategoriAd = c.CategoryName, UstKategoriNo = c.TopId }
					}).OrderBy(x => Guid.NewGuid()).Take(4).ToList();
		}
		public ProductDTO GetProductDetails(int id)
		{
			return (from p in DB.Products
					join c in DB.Categories on p.CategoryId equals c.Id
					join b in DB.Brands on p.BrandId equals b.Id
					where p.Id == id
					select new ProductDTO
					{
						Aciklama = p.Description,
						EklenmeTarih = p.CreatedDate,
						Fiyat = p.UnitPrice,
						Id = p.Id,
						IndFiyat = p.Discount,
						IndirimliMi = p.IsSpecial,
						KategoriNo = p.CategoryId,
						MarkaNo = p.BrandId,
						Resim = p.Image,
						ResimAdet = p.ImageCount,
						StokAdet = p.UnitInStock,
						UrunGorselleri = (from i in DB.ProductImages where i.ProductId == p.Id select new ProductImageDTO { Resim = i.Image }).ToList(),
						UrunAd = p.ProductName,
						Marka = new BrandDTO { Id = b.Id, MarkaAd = b.BrandName },
						Kategori = new CategoryDTO { Id = c.Id, KategoriAd = c.CategoryName, UstKategoriNo = c.TopId }
					}).FirstOrDefault() ?? new ProductDTO();
		}

		public IEnumerable<ProductDTO> GetContentProducts(int id)
		{
			IEnumerable<ProductDTO> list = new List<ProductDTO>();

			switch ((ContentType)id)
			{
				case ContentType.Slider: list = GetSliderProducts(); break;
				case ContentType.Special: list = GetSpecialProducts(); break;
				case ContentType.Latest: list = GetLatestProducts(); break;
				case ContentType.CriticStock: list = GetCriticStockProducts(); break;
				case ContentType.Feature: list = GetFeatureProducts(); break;
			}

			return list;
		}

		private IEnumerable<ProductDTO> GetFeatureProducts()
		{
			return (from p in DB.Products
					join c in DB.Categories on p.CategoryId equals c.Id
					join b in DB.Brands on p.BrandId equals b.Id
					select new ProductDTO
					{
						Aciklama = p.Description,
						EklenmeTarih = p.CreatedDate,
						Fiyat = p.UnitPrice,
						Id = p.Id,
						IndFiyat = p.Discount,
						IndirimliMi = p.IsSpecial,
						KategoriNo = p.CategoryId,
						MarkaNo = p.BrandId,
						Resim = p.Image,
						ResimAdet = p.ImageCount,
						StokAdet = p.UnitInStock,
						UrunAd = p.ProductName,
						Marka = new BrandDTO { Id = b.Id, MarkaAd = b.BrandName },
						Kategori = new CategoryDTO { Id = c.Id, KategoriAd = c.CategoryName, UstKategoriNo = c.TopId }
					}).OrderBy(x => x.EklenmeTarih).Take(15).ToList();
		}

		private IEnumerable<ProductDTO> GetCriticStockProducts()
		{
			return (from p in DB.Products
					join c in DB.Categories on p.CategoryId equals c.Id
					join b in DB.Brands on p.BrandId equals b.Id
					select new ProductDTO
					{
						Aciklama = p.Description,
						EklenmeTarih = p.CreatedDate,
						Fiyat = p.UnitPrice,
						Id = p.Id,
						IndFiyat = p.Discount,
						IndirimliMi = p.IsSpecial,
						KategoriNo = p.CategoryId,
						MarkaNo = p.BrandId,
						Resim = p.Image,
						ResimAdet = p.ImageCount,
						StokAdet = p.UnitInStock,
						UrunAd = p.ProductName,
						Marka = new BrandDTO { Id = b.Id, MarkaAd = b.BrandName },
						Kategori = new CategoryDTO { Id = c.Id, KategoriAd = c.CategoryName, UstKategoriNo = c.TopId }
					}).OrderBy(x => x.StokAdet).Take(6).ToList();
		}

		private IEnumerable<ProductDTO> GetLatestProducts()
		{
			return (from p in DB.Products
					join c in DB.Categories on p.CategoryId equals c.Id
					join b in DB.Brands on p.BrandId equals b.Id
					select new ProductDTO
					{
						Aciklama = p.Description,
						EklenmeTarih = p.CreatedDate,
						Fiyat = p.UnitPrice,
						Id = p.Id,
						IndFiyat = p.Discount,
						IndirimliMi = p.IsSpecial,
						KategoriNo = p.CategoryId,
						MarkaNo = p.BrandId,
						Resim = p.Image,
						ResimAdet = p.ImageCount,
						StokAdet = p.UnitInStock,
						UrunAd = p.ProductName,
						Marka = new BrandDTO { Id = b.Id, MarkaAd = b.BrandName },
						Kategori = new CategoryDTO { Id = c.Id, KategoriAd = c.CategoryName, UstKategoriNo = c.TopId }
					}).OrderByDescending(x => x.EklenmeTarih).Take(6).ToList();
		}

		private IEnumerable<ProductDTO> GetSpecialProducts()
		{
			return (from p in DB.Products
					join c in DB.Categories on p.CategoryId equals c.Id
					join b in DB.Brands on p.BrandId equals b.Id
					where p.IsSpecial == true
					select new ProductDTO
					{
						Aciklama = p.Description,
						EklenmeTarih = p.CreatedDate,
						Fiyat = p.UnitPrice,
						Id = p.Id,
						IndFiyat = p.Discount,
						IndirimliMi = p.IsSpecial,
						KategoriNo = p.CategoryId,
						MarkaNo = p.BrandId,
						Resim = p.Image,
						ResimAdet = p.ImageCount,
						StokAdet = p.UnitInStock,
						UrunAd = p.ProductName,
						Marka = new BrandDTO { Id = b.Id, MarkaAd = b.BrandName },
						Kategori = new CategoryDTO { Id = c.Id, KategoriAd = c.CategoryName, UstKategoriNo = c.TopId }
					}).OrderBy(x => Guid.NewGuid()).Take(6).ToList();
		}

		private IEnumerable<ProductDTO> GetSliderProducts()
		{
			return (from p in DB.Products
					join c in DB.Categories on p.CategoryId equals c.Id
					join b in DB.Brands on p.BrandId equals b.Id
					select new ProductDTO
					{
						Aciklama = p.Description,
						EklenmeTarih = p.CreatedDate,
						Fiyat = p.UnitPrice,
						Id = p.Id,
						IndFiyat = p.Discount,
						IndirimliMi = p.IsSpecial,
						KategoriNo = p.CategoryId,
						MarkaNo = p.BrandId,
						Resim = p.Image,
						ResimAdet = p.ImageCount,
						StokAdet = p.UnitInStock,
						UrunAd = p.ProductName,
						Marka = new BrandDTO { Id = b.Id, MarkaAd = b.BrandName },
						Kategori = new CategoryDTO { Id = c.Id, KategoriAd = c.CategoryName, UstKategoriNo = c.TopId }
					}).OrderBy(x => Guid.NewGuid()).Take(5).ToList();
		}

		public IEnumerable<ProductDTO> GetCategoryProducts(int id)
		{
			IEnumerable<ProductDTO> list;
			Category category = DB.Categories.Find(id) ?? new Category();

			if (category.TopId is null) //ana kategori 
			{
				list = (from p in DB.Products
						join c in DB.Categories on p.CategoryId equals c.Id
						join b in DB.Brands on p.BrandId equals b.Id
						where p.Category.TopId == id
						select new ProductDTO
						{
							Aciklama = p.Description,
							EklenmeTarih = p.CreatedDate,
							Fiyat = p.UnitPrice,
							Id = p.Id,
							IndFiyat = p.Discount,
							IndirimliMi = p.IsSpecial,
							KategoriNo = p.CategoryId,
							MarkaNo = p.BrandId,
							Resim = p.Image,
							ResimAdet = p.ImageCount,
							StokAdet = p.UnitInStock,
							UrunAd = p.ProductName,
							Marka = new BrandDTO { Id = b.Id, MarkaAd = b.BrandName },
							Kategori = new CategoryDTO { Id = c.Id, KategoriAd = c.CategoryName, UstKategoriNo = c.TopId }
						}).ToList();
			}
			else//alt kategori
			{
				list = (from p in DB.Products
						join c in DB.Categories on p.CategoryId equals c.Id
						join b in DB.Brands on p.BrandId equals b.Id
						where p.CategoryId == id
						select new ProductDTO
						{
							Aciklama = p.Description,
							EklenmeTarih = p.CreatedDate,
							Fiyat = p.UnitPrice,
							Id = p.Id,
							IndFiyat = p.Discount,
							IndirimliMi = p.IsSpecial,
							KategoriNo = p.CategoryId,
							MarkaNo = p.BrandId,
							Resim = p.Image,
							ResimAdet = p.ImageCount,
							StokAdet = p.UnitInStock,
							UrunAd = p.ProductName,
							Marka = new BrandDTO { Id = b.Id, MarkaAd = b.BrandName },
							Kategori = new CategoryDTO { Id = c.Id, KategoriAd = c.CategoryName, UstKategoriNo = c.TopId }
						}).ToList();
			}
			return list;
		}

		public void Add(Product entity)
		{
			DB.Add(entity);
			DB.SaveChanges();
		}

		public void Update(Product entity)
		{
			DB.Update(entity);
			DB.SaveChanges();
		}

		public void Delete(Product entity)
		{
			DB.Remove(entity);
			DB.SaveChanges();
		}
	}
}
