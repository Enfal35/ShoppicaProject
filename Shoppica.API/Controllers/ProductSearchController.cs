using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Shoppica.DataTransferObject;
using Shoppica.Service;

namespace Shoppica.API.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class ProductSearchController : ControllerBase
	{
		ProductService ps = new ProductService();
		[HttpGet("{text}")]
		public IEnumerable<ProductDTO> GetSearchProducts(string text)
		{
			return ps.GetSearchProducts(text);
		}
	}
}
