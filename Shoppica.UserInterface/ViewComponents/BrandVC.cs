using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Shoppica.UserInterface.ViewComponents
{
	public class BrandVC : ViewComponent
	{
		public IViewComponentResult Invoke()
		{
			var response = GlobalConfig.Client.GetAsync("Brand").Result;
			var json = response.Content.ReadAsStringAsync().Result;
			var brandList = JsonConvert.DeserializeObject<IEnumerable<BrandDTO>>(json);

			return View(brandList);
		}
	}
}
