using System.Net.Http.Headers;
using Mealfolio.APIAccess.ApiAccess;

namespace Mealfolio.Tests
{
	public class AuthHelper
	{
		private const string password = "Passw0rd!Passw0rd!Passw0rd!Passw0rd!";
	public static async Task AuthorizeClient(HttpClient client){
			AuthAccess _authAccess = new AuthAccess(client);
			string token = await _authAccess.GetTokenAsync(password);
			client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
		}
	}
}
