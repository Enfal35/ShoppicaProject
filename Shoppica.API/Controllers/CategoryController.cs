using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Shoppica.DataTransferObject;
using Shoppica.Service;

namespace Shoppica.API.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class CategoryController : ControllerBase
	{
		CategoryService cs = new CategoryService();
		[HttpGet]
		public IEnumerable<CategoryDTO> GetCategories()
		{
			return cs.GetAll();
		}
		[HttpGet("{id}")]
		public IEnumerable<CategoryDTO> GetCategoriesById(int id)
		{
			return cs.GetById(id);
		}
	}
}
