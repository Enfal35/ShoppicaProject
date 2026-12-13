using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Shoppica.UserInterface.Controllers
{
	public class BrandController : Controller
	{
		public async Task<IActionResult> Index()
		{
			var response = await GlobalConfig.Client.GetAsync("Brand");
			var json=await response.Content.ReadAsStringAsync();
			var brandList = JsonConvert.DeserializeObject<IEnumerable<BrandDTO>>(json);

			return View(brandList);
		}
	}
}
