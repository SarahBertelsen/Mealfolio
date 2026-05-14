using Mealfolio.Models.Models;
using Mealfolio.DTOs.DTOs;

namespace Mealfolio.APIAccess.ApiAccess
{
	public interface IUserAccess
	{
		public void AddAuthentication(string token);
		public Task PutUserAsync(User user);
		public Task<User?> PostUserAsync(UserDTO userDTO);
		public Task<User?> GetUserByIdAsync(int id);
		public Task DeleteUserByIdAsync(int id);
		public Task<User?> GetUserByMailAsync(string mail);
		public Task<int> GetListCountByUserIdAsync(int userId);
		Task<IEnumerable<Invitation?>> GetInvitationsByUserAsync(int userId);
		Task<IEnumerable<User>> GetAllUsersAsync();
        public Task<IEnumerable<ShoppingList?>> GetAllShoppingListsByUserIdAsync(int id);

    }
}
