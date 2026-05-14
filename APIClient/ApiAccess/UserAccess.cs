using Mealfolio.DTOs.DTOConverts;
using Mealfolio.DTOs.DTOs;
using Mealfolio.Models.Exceptions;
using Mealfolio.Models.Models;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace Mealfolio.APIAccess.ApiAccess
{
    public class UserAccess : IUserAccess
    {
        private readonly HttpClient httpClient;
        //private const string APIURI = "http://localhost:5222";
        private const string APIURI = "https://localhost:7013";

        public UserAccess()
        {
            HttpClientHandler handler = new HttpClientHandler();
            handler.ServerCertificateCustomValidationCallback =
            HttpClientHandler.DangerousAcceptAnyServerCertificateValidator;
            httpClient = new HttpClient(handler);
            httpClient.BaseAddress = new Uri(APIURI);

        }

        // bruges i test
        public UserAccess(HttpClient httpClient)
        {
            this.httpClient = httpClient;
        }

        public async Task<User?> PostUserAsync(UserDTO userDTO)
        {
            User? foundUser = null;
            string url = $"api/users";
            HttpResponseMessage response = await httpClient.PostAsync(url, JsonContent.Create(userDTO));
            if (response != null)
            {
                string responseJson = await response.Content.ReadAsStringAsync();
                foundUser = JsonConvert.DeserializeObject<User>(responseJson);
            }

            return foundUser;
        }

        public async Task DeleteUserByIdAsync(int id)
        {
            HttpResponseMessage response = await httpClient.DeleteAsync($"api/users/{id}");
            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException($"Der opstod en fejl ved sletning af bruger: {response.StatusCode}");
            }
        }

        public async Task PutUserAsync(User user)
        {
            HttpResponseMessage response = await httpClient.PutAsJsonAsync($"api/users/", user);
        }

        /* ShoppingLists */
        public async Task<IEnumerable<ShoppingList?>> GetAllShoppingListsByUserIdAsync(int userId)
        {
            string url = $"api/users/{userId}/shoppinglist";
            try
            {
                HttpResponseMessage response = await httpClient.GetAsync(url);
                if (!response.IsSuccessStatusCode)
                {
                    throw new HttpRequestException($"Der var en fejl på serveren: {response.StatusCode}");
                }
                string responseContent = await response.Content.ReadAsStringAsync();
                List<ShoppingListDTO> shoppingListDTOs = JsonConvert.DeserializeObject<IEnumerable<ShoppingListDTO?>>(responseContent).ToList();
                List<ShoppingList> shoppingLists = new List<ShoppingList>();
                foreach (ShoppingListDTO shoppingListDTO in shoppingListDTOs){
                    shoppingLists.Add(ShoppingListDTOConvert.GetShoppingList(shoppingListDTO));
                }

				return shoppingLists;
            }
            catch (HttpRequestException ex)
            {
                throw new GetShoppingListsByUserException("Der kunne ikke oprettes forbindelse til serveren", ex);
            }
            catch (JsonException ex)
            {
                throw new GetShoppingListsByUserException("Fejl ved deserialisering af indkøbslister", ex);

            }
        }
        public async Task<User?> GetUserByMailAsync(string mail)
        {
            string url = $"api/users/mail/{mail}";
            HttpResponseMessage response = await httpClient.GetAsync(url);
            if (response != null && response.IsSuccessStatusCode)
            {
                string json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<User>(json);
            }
            return null;
        }
        public async Task<User?> GetUserByIdAsync(int id)
        {
            User? foundUser = null;
            HttpResponseMessage response = await httpClient.GetAsync($"api/users/{id}");
            if (response != null)
            {
                string json = await response.Content.ReadAsStringAsync();
                foundUser = JsonConvert.DeserializeObject<User>(json);
            }

            return foundUser;
        }

        public async Task<IEnumerable<User>> GetAllUsersAsync()
        {
            IEnumerable<User> allUsers = new List<User>();
            HttpResponseMessage response = await httpClient.GetAsync("api/users");
            if (response != null)
            {
                string json = await response.Content.ReadAsStringAsync();
                allUsers = JsonConvert.DeserializeObject<IEnumerable<User>>(json);
            }
            return allUsers;
        }

        public async Task<int> GetListCountByUserIdAsync(int userId)
        {
            string url = $"api/users/{userId}/listcount";
            HttpResponseMessage response = await httpClient.GetAsync(url);
            if (response != null)
            {
                string responseJson = await response.Content.ReadAsStringAsync();
                return int.Parse(responseJson);
            }
            return 0;
        }

        public async Task<IEnumerable<Invitation?>> GetInvitationsByUserAsync(int userId)
        {
            IEnumerable<Invitation> foundInvitations = new List<Invitation>();
            string url = $"api/shoppinglists/{userId}/invitations";
            HttpResponseMessage response = await httpClient.GetAsync(url);
            if (response != null)
            {
                string responseJson = await response.Content.ReadAsStringAsync();
                foundInvitations = JsonConvert.DeserializeObject<IEnumerable<Invitation>>(responseJson);
            }

            return foundInvitations;
        }

        public void AddAuthentication(string token)
        {
            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }
    }
}
