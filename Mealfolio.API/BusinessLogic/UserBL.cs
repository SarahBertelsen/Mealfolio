using Mealfolio.DataAccess.DataAccess;
using Mealfolio.DTOs.DTOConverts;
using Mealfolio.DTOs.DTOs;
using Mealfolio.Models.Exceptions;
using Mealfolio.Models.Models;
using Microsoft.AspNetCore.Identity;
using System.Net.Mail;

namespace Mealfolio.API.BusinessLogic
{
    public class UserBL : IUserBL
    {
        private readonly IUserDAO _userDAO;
        private readonly IShoppingListDAO _shoppingListDAO;

        public UserBL(IUserDAO userDAO, IShoppingListDAO shoppingListDAO)
        {
            _userDAO = userDAO;
            _shoppingListDAO = shoppingListDAO;
        }

        /* Users */
        public User CreateUser(string fName, string lName, string email, string phone, Role role)
        {
            if (!IsValidMail(email))
                throw new UserException("Email er ugyldig.");

            if (!IsValidPhone(phone))
                throw new UserException("Telefonnummer er ugyldigt.");

            ValidationHelper.IsValidNameUsers(fName);
            ValidationHelper.IsValidNameUsers(lName);
            User user = new User(fName, lName, email, phone, role);
            return _userDAO.CreateNewUser(user);
        }

        public async Task DeleteUserByIdAsync(int userId)
        {
            try{
				_userDAO.DeleteUserById(userId);
			} catch{
                throw new Exception();
            }

            //try
            //{
            //    //Slet bruger i egen database
            //    _userDAO.DeleteUserById(userId);

            //    //Slet identity bruger
            //    IdentityUser? idUser = await _userManager.FindByEmailAsync(user.Mail);
            //    if (idUser != null)
            //    {
            //        IdentityResult result = await _userManager.DeleteAsync(idUser);
            //        if (!result.Succeeded)
            //        {
            //            //Genskaber brugeren ved fejl i sletning af identity bruger
            //            _userDAO.CreateNewUser(user);
            //            throw new UserException("Fejl ved sletning af Identity bruger... Prøv igen");
            //        }
            //    }
            //}
            //catch (UserException)
            //{
            //    throw;
            //}
            //catch (Exception ex)
            //{
            //    throw new UserException($"Der opstod en fejl ved sletning af bruger: {ex.Message}");
            //}
        }

        public IEnumerable<ShoppingListDTO> GetShoppingListsByUserId(int userId)
        {
            User? user = _userDAO.GetUserById(userId);
            if (user == null)
                throw new UserException("Brugeren findes ikke...");

            IEnumerable<ShoppingList> shoppingLists = _shoppingListDAO.GetAllShoppingListsByUserId(userId);
            return ShoppingListDTOConvert.GetShoppingListDTOs(shoppingLists);
        }
        public int GetListCountByUserId(int userId)
        {
            if (userId <= 0)
                throw new UserException("Ugyldigt bruger-id...");

            return _userDAO.GetListCountByUserId(userId);
        }

        public IEnumerable<User> GetAllUsers()
        {
            return _userDAO.getAllUsers();
        }

        public User? GetUserById(int userId)
        {
            if (userId <= 0)
                throw new UserException("Ugyldigt bruger-id...");

            return _userDAO.GetUserById(userId);
        }

        public User? GetUserByMail(string email)
        {
            if(!IsValidMail(email))
                throw new InvalidInputException("Ugyldig email...");
           
            return _userDAO.GetUserByMail(email);
        }
        public void UpdateUser(UserDTO userDTO)
        {
            if (!IsValid(userDTO))
                throw new InvalidUserDTOException("Bruger er ugyldig...");

            User user = new User(userDTO.FName, userDTO.LName, userDTO.Mail, userDTO.Phone, userDTO.Role);
            _userDAO.UpdateUser(user);
        }

        /* Business logic helpers */
        private bool IsValid(UserDTO userDTO)
        {
            if (userDTO == null)
            {
                throw new InvalidUserDTOException("BrugerDTO er null.");
            }

            ValidationHelper.IsValidNameUsers(userDTO.FName);
            ValidationHelper.IsValidNameUsers(userDTO.LName);
            IsValidMail(userDTO.Mail);
            IsValidPhone(userDTO.Phone);

            return true;
        }


        private bool IsValidMail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            try
            {
                //MailAddress validerer emailen og kaster en exception hvis den er ugyldig
                var addr = new MailAddress(email);

                //Vi sikrer at inputtet er korrekt formateret og ikke bare indeholder et gyldigt email format
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        private bool IsValidPhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
            {
                throw new InvalidInputException("Telefonnummer må ikke være tomt...");
            }

            if (!phone.All(c => char.IsDigit(c)))
            {
                throw new InvalidInputException("Telefonnummer må kun være tal.");
            }

            if (phone.Length != 8)
            {
                throw new InvalidInputException("Telefonnummer skal være præcis 8 cifre langt.");
            }

            return true;
        }
    }
}
