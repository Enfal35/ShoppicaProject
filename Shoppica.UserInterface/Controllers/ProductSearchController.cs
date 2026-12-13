using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Shoppica.UserInterface.Controllers
{
	public class ProductSearchController : Controller
	{
		public async Task<IActionResult> Index(string text)
		{
			var response = await GlobalConfig.Client.GetAsync("ProductSearch/" + text);
			var content = await response.Content.ReadAsStringAsync();
			var productList = JsonConvert.DeserializeObject<IEnumerable<ProductDTO>>(content);
			return View(productList);
		}
	}
}
