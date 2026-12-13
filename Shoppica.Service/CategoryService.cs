using Shoppica.Core;
using Shoppica.DataTransferObject;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shoppica.Service
{
	public class CategoryService : BaseService, IBaseService<Category, CategoryDTO>
	{
		public void Add(Category entity)
		{
			DB.Add(entity);
			DB.SaveChanges();
		}

		public void Delete(Category entity)
		{
			DB.Remove(entity);
			DB.SaveChanges();
		}

		public void Update(Category entity)
		{
			DB.Update(entity);
			DB.SaveChanges();
		}
		public IEnumerable<CategoryDTO> GetAll()
		{
			return (from c in DB.Categories
					where c.TopId == null
					select new CategoryDTO
					{
						Id = c.Id,
						KategoriAd = c.CategoryName,
						UstKategoriNo = c.TopId,
						AltKategoriler = (from a in DB.Categories
										  where a.TopId == c.Id
										  select new CategoryDTO
										  {
											  Id = a.Id,
											  KategoriAd = a.CategoryName,
											  UstKategoriNo = a.TopId,
											  //AltKategoriler = null
										  }).ToList()
					}).ToList();

		}
		public IEnumerable<CategoryDTO> GetById(int id)
		{
			IEnumerable<CategoryDTO> list;

			Category? category = DB.Categories.Find(id);

			if (category.TopId is null)//ana kategori
			{
				list = (from c in DB.Categories
						where c.TopId == id
						select new CategoryDTO
						{
							Id = c.Id,
							KategoriAd = c.CategoryName,
							UstKategoriNo = c.TopId,
							AltKategoriler = (from a in DB.Categories
											  where a.TopId == c.Id
											  select new CategoryDTO
											  {
												  Id = a.Id,
												  KategoriAd = a.CategoryName,
												  UstKategoriNo = a.TopId,
												  //AltKategoriler = null
											  }).ToList()
						}).ToList();
			}
			else//alt kategori
			{
				list = (from c in DB.Categories
						where c.TopId == category.TopId
						select new CategoryDTO
						{
							Id = c.Id,
							KategoriAd = c.CategoryName,
							UstKategoriNo = c.TopId,
							AltKategoriler = (from a in DB.Categories
											  where a.TopId == c.Id
											  select new CategoryDTO
											  {
												  Id = a.Id,
												  KategoriAd = a.CategoryName,
												  UstKategoriNo = a.TopId,
												  //AltKategoriler = null
											  }).ToList()
						}).ToList();
			}

			return list;

		}


	}
}
