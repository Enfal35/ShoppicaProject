using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Shoppica.UserInterface.ViewComponents
{
	public class SpecialVC : ViewComponent
	{
		public IViewComponentResult Invoke()
		{
			var response = GlobalConfig.Client.GetAsync("Product/2").Result;
			var json = response.Content.ReadAsStringAsync().Result;
			var productList = JsonConvert.DeserializeObject<IEnumerable<ProductDTO>>(json);
			return View(productList);
		}
	}
}
