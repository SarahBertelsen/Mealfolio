using Mealfolio.DTOs.DTOs;
using Mealfolio.Models.Models;

namespace Mealfolio.API.BusinessLogic
{
    public interface IUserBL
    {
        public User CreateUser(string fName, string lName, string email, string phone, Role role);
        public Task DeleteUserByIdAsync(int userId);
        public User? GetUserById(int userId);
        public User? GetUserByMail(string email);
        public void UpdateUser(UserDTO userDTO);
        public int GetListCountByUserId(int userId);
        public IEnumerable<User> GetAllUsers();
        public IEnumerable<ShoppingListDTO> GetShoppingListsByUserId(int userId);
    }
}
