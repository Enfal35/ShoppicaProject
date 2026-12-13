using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Shoppica.UserInterface.Controllers
{
	public class ProductController : Controller
	{
		public async Task<IActionResult> GetProducts(int id)
		{
			var response = await GlobalConfig.Client.GetAsync("CategoryProducts/" + id);
			var json = await response.Content.ReadAsStringAsync();
			var productList = JsonConvert.DeserializeObject<IEnumerable<ProductDTO>>(json);

			return View(productList);
		}
		public async Task<IActionResult> GetProducts2(int id)
		{
			var response = await GlobalConfig.Client.GetAsync("CategoryProducts/" + id);
			var json = await response.Content.ReadAsStringAsync();
			var productList = JsonConvert.DeserializeObject<IEnumerable<ProductDTO>>(json);

			return View(productList);
		}
		public async Task<IActionResult> GetProductDetails(int id)
		{
			var response = await GlobalConfig.Client.GetAsync("ProductDetails/" + id);
			var json = await response.Content.ReadAsStringAsync();
			var product = JsonConvert.DeserializeObject<ProductDTO>(json);

			return View(product);
		}
	}
}
