using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Shoppica.UserInterface.ViewComponents
{
	public class CartVC : ViewComponent
	{
		public IViewComponentResult Invoke()
		{
			var response = GlobalConfig.Client.GetAsync("Cart").Result;
			var json = response.Content.ReadAsStringAsync().Result;
			var cartList = JsonConvert.DeserializeObject<IEnumerable<CartDTO>>(json);

			return View(cartList);
		}
	}
}
