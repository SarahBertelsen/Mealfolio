using System.Net.Http.Headers;
using Mealfolio.Models.Exceptions;
using Mealfolio.Models.Models;
using Newtonsoft.Json;

namespace Mealfolio.APIAccess.ApiAccess
{
    public class ProductAccess : IProductAccess
    {
        private readonly HttpClient httpClient;

        public ProductAccess()
        {
            HttpClientHandler handler = new HttpClientHandler();
            handler.ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator;
            httpClient = new HttpClient(handler);
            httpClient.BaseAddress = new Uri("https://localhost:7013");
		}

        // Bruges i tests
        public ProductAccess(HttpClient httpClient)
        {
            this.httpClient = httpClient;
        }

        public void AddAuthentication(string token)
		{
			httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
		}

		public async Task<Product?> GetProductByNameAsync(string name)
        {
            string url = $"api/products/{name}";
            try
            {
                HttpResponseMessage response = await httpClient.GetAsync(url);
                if (!response.IsSuccessStatusCode)
                {
                    throw new HttpRequestException($"Der var en fejl på serveren: {response.StatusCode}");
                }
                string responseContent = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<Product?>(responseContent);
            }
            catch (HttpRequestException ex)
            {
                throw new GetProductByNameException("Der kunne ikke oprettes forbindelse til serveren", ex); ;
            }
            catch (JsonException ex)
            {
                throw new GetProductByNameException("Fejl ved deserialisering af produktet", ex);


			}

        }
    }
}
