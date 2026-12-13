using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Shoppica.UserInterface.ViewComponents
{
	public class SameCategoryVC : ViewComponent
	{
		public IViewComponentResult Invoke(int id)
		{
			var response = GlobalConfig.Client.GetAsync("SameCategory/" + id).Result;
			var json = response.Content.ReadAsStringAsync().Result;
			var productList = JsonConvert.DeserializeObject<IEnumerable<ProductDTO>>(json);

			return View(productList);
		}
	}
}
