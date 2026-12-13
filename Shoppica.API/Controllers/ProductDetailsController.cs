using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Shoppica.DataTransferObject;
using Shoppica.Service;

namespace Shoppica.API.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class ProductDetailsController : ControllerBase
	{
		ProductService ps = new ProductService();
		[HttpGet("{id}")]
		public ProductDTO GetContent(int id)
		{
			return ps.GetProductDetails(id);
		}
	}
}
