

namespace Mealfolio.APIAccess.ApiAccess
{
	public interface IAuthAccess
	{
		public Task<string> GetTokenAsync(string password);
	}
}
