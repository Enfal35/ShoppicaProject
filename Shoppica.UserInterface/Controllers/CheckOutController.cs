using Microsoft.AspNetCore.Mvc;

namespace Shoppica.UserInterface.Controllers
{
	public class CheckOutController : Controller
	{
		public IActionResult Index()
		{
			return View();
		}
	}
}
