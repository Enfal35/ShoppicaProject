using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Shoppica.UserInterface.ViewComponents
{
	public class FooterVC : ViewComponent
	{
		public IViewComponentResult Invoke()
		{
			var response = GlobalConfig.Client.GetAsync("Category").Result;
			var json = response.Content.ReadAsStringAsync().Result;
			var categoryList = JsonConvert.DeserializeObject<IEnumerable<CategoryDTO>>(json).Take(6);
			return View(categoryList);
		}
	}
}
