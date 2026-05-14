using System.Net.Http.Headers;
using System.Net.Http.Json;
using Mealfolio.DTOs.DTOs;
using Mealfolio.Models.Exceptions;

namespace Mealfolio.APIAccess.ApiAccess
{
    public class OrderlineAccess : IOrderlineAccess
    {
        private readonly HttpClient httpClient;

        //Bruges i produktion
        public OrderlineAccess()
        {
            HttpClientHandler handler = new HttpClientHandler();
            handler.ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator;
            this.httpClient = new HttpClient(handler);
            this.httpClient.BaseAddress = new Uri("https://localhost:7013");
		}

        // Bruges i tests
        public OrderlineAccess(HttpClient httpClient)
        {
            this.httpClient = httpClient;
        }

		public void AddAuthentication(string token)
		{
			httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
		}

		public async Task PostOrderlineAsync(OrderlineDTO orderlineDTO, int shoppingListId)
        {
            string url = $"api/shoppinglists/{shoppingListId}/orderlines";

            try
            {
                HttpResponseMessage response = await httpClient.PostAsync(url, JsonContent.Create(orderlineDTO));
                if (!response.IsSuccessStatusCode)
                {
                    throw new HttpRequestException($"Der var en fejl på serveren: {response.StatusCode}");
                }
                
            }
            catch (HttpRequestException ex)
            {
                throw new CreateOrderlineException("Der kunne ikke oprettes forbindelse til serveren", ex);

			}
        }
    }
}
