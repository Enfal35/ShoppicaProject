using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Shoppica.UserInterface.ViewComponents
{
	public class SubCategoriesVC : ViewComponent
	{
		public IViewComponentResult Invoke(int id)
		{
			var response = GlobalConfig.Client.GetAsync("Category/" + id).Result;
			var json = response.Content.ReadAsStringAsync().Result;
			var categoryList = JsonConvert.DeserializeObject<IEnumerable<CategoryDTO>>(json).Take(6);
			return View(categoryList);
		}
	}
}
