using Shoppica.Core;
using Shoppica.DataTransferObject;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shoppica.Service
{
	public class CartService : BaseService
	{
		public void Add(CartDTO entity)
		{
			Cart? cart = DB.Carts.Where(x => x.ProductId == entity.UrunNo).FirstOrDefault();
			Cart cart1 = new Cart
			{
				ProductId = entity.UrunNo,
				Quantity = entity.Adet,
			};
			if (cart is null)//ADD
			{
				DB.Add(cart1);
			}
			else//UPDATE
			{
				cart.Quantity += cart1.Quantity;
				DB.Update(cart);
			}

			DB.SaveChanges();
		}
		public void Delete(int id)
		{
			Cart? cart = DB.Carts.Where(x => x.Id == id).FirstOrDefault();
			if (cart is not null)
			{
				DB.Remove(cart);
				DB.SaveChanges();
			}
		}
		public IEnumerable<CartDTO> GetAll()
		{
			IEnumerable<CartDTO> list;

			list = from c in DB.Carts
				   join p in DB.Products on c.ProductId equals p.Id
				   join b in DB.Brands on p.BrandId equals b.Id
				   select new CartDTO
				   {
					   Id = c.Id,
					   UrunNo = c.ProductId,
					   Adet = c.Quantity,
					   Urun = new ProductDTO { Id = p.Id, UrunAd = p.ProductName, Resim = p.Image, IndFiyat = p.Discount, Marka = new BrandDTO { MarkaAd = b.BrandName } }
				   };
			return list;
		}


	}
}
