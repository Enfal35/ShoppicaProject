using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Shoppica.DataTransferObject;
using Shoppica.Service;

namespace Shoppica.API.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class CartController : ControllerBase
	{
		CartService cs = new CartService();
		[HttpGet]
		public IEnumerable<CartDTO> GetCarts()
		{
			return cs.GetAll();
		}
		[HttpPost]
		public void Post(CartDTO cart)
		{
			cs.Add(cart);
		}
		[HttpDelete("{id}")]
		public void Delete(int id)
		{
			cs.Delete(id);
		}
	}
}
