using System.Net.Http.Headers;

namespace Shoppica.UserInterface
{
	public static class GlobalConfig
	{
		public static HttpClient Client;
		static GlobalConfig()
		{
			Client = new HttpClient();
			Client.BaseAddress = new Uri("https://localhost:7073/api/");
			Client.DefaultRequestHeaders.Clear();
			Client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
		}
	}
}
