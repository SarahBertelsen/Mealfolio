using System.Net.Http.Headers;
using System.Net.Http.Json;
using Mealfolio.DTOs.DTOConverts;
using Mealfolio.DTOs.DTOs;
using Mealfolio.Models.Exceptions;
using Mealfolio.Models.Models;
using Newtonsoft.Json;

namespace Mealfolio.APIAccess.ApiAccess
{
    public class ShoppingListAccess : IShoppingListAccess
    {
        private readonly HttpClient httpClient;

        //Bruges i produktion
        public ShoppingListAccess()
        {
            HttpClientHandler handler = new HttpClientHandler();
            handler.ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator;
            this.httpClient = new HttpClient(handler);
            this.httpClient.BaseAddress = new Uri("https://localhost:7013");
		}

        // Bruges i tests
        public ShoppingListAccess(HttpClient httpClient)
        {
            this.httpClient = httpClient;
        }

        public async Task PostAsync(ShoppingListDTO shoppingListDTO)
        {
            string url = $"api/shoppinglists";

            HttpResponseMessage response = await httpClient.PostAsync(url, JsonContent.Create(shoppingListDTO));
            if (!response.IsSuccessStatusCode)
            {
                throw new ShoppingListCreationException("Fejl ved oprettelse af indkøbsliste: " + response.StatusCode);
            }
        }

        /* Orderlines */
        public async Task DeleteOrderlineAsync(int orderlineId)
        {
            string url = $"api/shoppinglists/orderlines/{orderlineId}";
            try
            {
                HttpResponseMessage response = await httpClient.DeleteAsync(url);
                if (!response.IsSuccessStatusCode)
                {
                    throw new HttpRequestException($"Der var en fejl på serveren: {response.StatusCode}");
                }
            }
            catch (Exception ex)
            {
                throw new DeleteOrderlineException("Noget gik galt!", ex);
            }
        }

        public async Task PostOrderlineToShoppingListAsync(int shoppingListId, OrderlineDTO orderlineDTO)
        {
			string url = $"api/shoppinglists/{shoppingListId}/Orderlines";
			HttpResponseMessage response = await httpClient.PostAsync(url, JsonContent.Create(orderlineDTO));
			if (!response.IsSuccessStatusCode)
			{
				throw new OrderlineShoppingListConnectionException("Fejl ved tilføjelse af orderline: " + response.StatusCode);
			}
		}

        /* Invitations */
        public async Task PostShoppingListInvitationAsync(int listId, string userEmail)
        {
            string url = $"/api/shoppinglists/{listId}/invitations";

            try
            {
                HttpResponseMessage response = await httpClient.PostAsync(url, JsonContent.Create(userEmail));
                if (!response.IsSuccessStatusCode) {
                    throw new HttpRequestException ($"Der var en fejl på serveren: {response.StatusCode}");
                }
            }
            catch (HttpRequestException ex)
            {
                throw new ShoppingListInvitationException("Fejl ved oprettelse af invitation: " + ex.Message, ex);
            }
        }


        public async Task AcceptShoppingListInvitationAsync(Invitation invitation)
        {
            string url = $"api/shoppinglists/invitations/accept";
            try
            {
                HttpResponseMessage response = await httpClient.PostAsync(url, JsonContent.Create(invitation));
                if (!response.IsSuccessStatusCode)
                {
                    throw new HttpRequestException($"Der var en fejl på serveren: {response.StatusCode}");
                }

            }
            catch (HttpRequestException ex)
            {
                throw new ShoppingListInvitationException("Fejl ved accept af invitation: " + ex.Message, ex);
            }
        }
        public async Task<IEnumerable<Invitation>> GetInvitationsByUserIdAsync(int userId)
        {
            string url = $"api/shoppinglists/invitations/{userId}";
            try
            {
                HttpResponseMessage response = await httpClient.GetAsync(url);
                if (!response.IsSuccessStatusCode)
                {
                    throw new HttpRequestException($"Der var en fejl på serveren: {response.StatusCode}");
                }
                string responseContent = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<IEnumerable<Invitation>>(responseContent);
            }
            catch (HttpRequestException ex)
            {
                throw new ShoppingListInvitationException("Der kunne ikke oprettes forbindelse til serveren", ex);
            }
            catch (JsonException ex)
            {
                throw new ShoppingListInvitationException("Fejl ved deserialisering af invitationer", ex);
            }
        }

		public void AddAuthentication(string token)
		{
			httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
		}
	}
}
