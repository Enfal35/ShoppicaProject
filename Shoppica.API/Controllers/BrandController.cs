using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Shoppica.DataTransferObject;
using Shoppica.Service;

namespace Shoppica.API.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class BrandController : ControllerBase
	{
		BrandService bs = new BrandService();
		[HttpGet]
		public IEnumerable<BrandDTO> GetBrands()
		{
			return bs.GetAll();
		}
		[HttpGet("{id}")]
		public BrandDTO GetByID(int id)
		{
			return bs.GetById(id);
		}
	}
}
