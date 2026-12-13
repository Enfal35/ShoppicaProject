using Shoppica.Core;
using Shoppica.DataTransferObject;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shoppica.Service
{
	public class BrandService : BaseService, IBaseService<Brand, BrandDTO>
	{
		public void Add(Brand entity)
		{
			DB.Add(entity);
			DB.SaveChanges();
		}

		public void Delete(Brand entity)
		{
			DB.Remove(entity);
			DB.SaveChanges();
		}

		public Brand DTO2Model(BrandDTO entity)
		{
			return new Brand { Id = entity.Id, BrandName = entity.MarkaAd };
		}

		public IEnumerable<BrandDTO> GetAll()
		{
			IEnumerable<BrandDTO> list;

			//list = DB.Brands.Select(x => Model2DTO(x)).ToList();

			list = from b in DB.Brands select Model2DTO(b);

			return list;
		}

		public BrandDTO GetById(int id)
		{
			//var brand = DB.Brands.Where(x => x.Id == id).Select(x => Model2DTO(x)).FirstOrDefault();

			var brand = (from b in DB.Brands where b.Id == id select Model2DTO(b)).FirstOrDefault();

			return brand;
		}

		public static BrandDTO Model2DTO(Brand entity)
		{
			return new BrandDTO { Id = entity.Id, MarkaAd = entity.BrandName };
		}

		public void Update(Brand entity)
		{
			DB.Update(entity);
			DB.SaveChanges();
		}
	}
}
