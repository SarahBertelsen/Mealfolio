using System.Net;
using System.Net.Http.Json;

namespace Mealfolio.APIAccess.ApiAccess
{
	public class AuthAccess : IAuthAccess
	{
		private readonly HttpClient httpClient;

		//Bruges i produktion
		public AuthAccess()
		{
			HttpClientHandler handler = new HttpClientHandler();
			handler.ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator;
			this.httpClient = new HttpClient(handler);
			this.httpClient.BaseAddress = new Uri("https://localhost:7013");
		}

		// Bruges i tests
		public AuthAccess(HttpClient httpClient)
		{
			this.httpClient = httpClient;
		}

		public async Task<string> GetTokenAsync(string password)
		{
			string url = $"api/auth/token";

			try
			{
				HttpResponseMessage response = await httpClient.PostAsync(url, JsonContent.Create(password));
				if (response.StatusCode == HttpStatusCode.Unauthorized)
				{
					throw new UnauthorizedAccessException($"Forkert adgandskode");
				}

				if (!response.IsSuccessStatusCode){
					throw new HttpRequestException($"Der var en fejl på serveren: {response.StatusCode}");
				}

				string responseContent = await response.Content.ReadAsStringAsync();
				return responseContent;

			}
			catch (HttpRequestException ex)
			{
				throw new HttpRequestException("Der kunne ikke oprettes forbindelse til serveren", ex);

			}
		}
	}
}
