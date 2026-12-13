using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Shoppica.DataTransferObject;
using Shoppica.Service;

namespace Shoppica.API.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class SameCategoryController : ControllerBase
	{
		ProductService ps = new ProductService();
		[HttpGet("{id}")]
		public IEnumerable<ProductDTO> GetProducts(int id)
		{
			return ps.GetSameCategoryProducts(id);
		}
	}
}
