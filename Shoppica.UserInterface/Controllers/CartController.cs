using Microsoft.AspNetCore.Mvc;
using Microsoft.Build.Framework;
using Newtonsoft.Json;
using System.Text;

namespace Shoppica.UserInterface.Controllers
{
	public class CartController : Controller
	{
		public async Task<IActionResult> Index()
		{
			var response = await GlobalConfig.Client.GetAsync("Cart");
			var json = await response.Content.ReadAsStringAsync();
			var list = JsonConvert.DeserializeObject<IEnumerable<CartDTO>>(json);
			return View(list);
		}

		public async Task<IActionResult> CartAdd(int id, int quan = 1)
		{
			CartDTO cartDTO = new CartDTO() { UrunNo = id, Adet = quan };
			try
			{
				var json = JsonConvert.SerializeObject(cartDTO);
				StringContent content = new StringContent(json, Encoding.UTF8, "application/json");
				var response = await GlobalConfig.Client.PostAsync("Cart", content);
				return RedirectToAction("Index", "Cart");
			}
			catch
			{
				return View(cartDTO);
			}
		}
		public async Task<IActionResult> CartDelete(int id)
		{
			var response = await GlobalConfig.Client.DeleteAsync("Cart/" + id);

			return RedirectToAction("Index", "Cart");
		}
	}
}
