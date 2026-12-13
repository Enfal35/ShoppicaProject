using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Shoppica.UserInterface.ViewComponents
{
	public class RightCategoriesVC : ViewComponent
	{
		public IViewComponentResult Invoke(int id)
		{
			var response = GlobalConfig.Client.GetAsync("Category/").Result;
			var json = response.Content.ReadAsStringAsync().Result;
			var categoryList = JsonConvert.DeserializeObject<IEnumerable<CategoryDTO>>(json);
			ViewBag.Id = id;

			return View(categoryList);
		}
	}
}
