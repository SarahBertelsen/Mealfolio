using Mealfolio.DataAccess.DataAccess;
using Mealfolio.DTOs.DTOConverts;
using Mealfolio.DTOs.DTOs;
using Mealfolio.Models.Exceptions;
using Mealfolio.Models.Models;
using System.Net.Mail;
using System.Runtime.InteropServices;

namespace Mealfolio.API.BusinessLogic
{
    public class ShoppingListBL : IShoppingListBL
    {
        private readonly IShoppingListDAO _shoppingListDAO;
        private readonly IUserDAO _userDAO;
        public ShoppingListBL(IShoppingListDAO shoppingListDAO, IUserDAO userDAO)
        {
            _shoppingListDAO = shoppingListDAO;
            _userDAO = userDAO;
        }

        /* ShoppingLists */
        public void CreateShoppingList(ShoppingListDTO shoppingListDTO)
        {
            if (shoppingListDTO == null)
                throw new ShoppingListCreationException("Indkøbsliste er ugyldig...");

            if (!HasUser(shoppingListDTO))
                throw new ShoppingListCreationException("Der skal være en ejer af indkøbslisten...");

            ValidationHelper.IsValidNameProductAndList(shoppingListDTO.Name);

            string name = shoppingListDTO.Name;
            int ownerId = shoppingListDTO.Owner.Id;

            _shoppingListDAO.CreateNewShoppingList(name, ownerId);
        }

        /* Invitations */
        public void CreateShoppingListInvitation(int shoppingListId, string email)
        {
            if (!IsValidMail(email))
                throw new InvalidInputException("Email er ugyldig...");

            User? user = _userDAO.GetUserByMail(email);

            if (user == null)
                throw new DatabaseException("Bruger ikke fundet i databasen...");

            bool shoppingListExists = ShoppingListExists(shoppingListId);
            if (!shoppingListExists)
                throw new ShoppingListInvitationException("Indkøbslisten eksisterer ikke...");

            bool invitationExists = _shoppingListDAO.InvitationExists(shoppingListId, user.Id);
            if (invitationExists)
                throw new ShoppingListInvitationException("Brugeren har allerede en invitation til denne indkøbsliste...");

            _shoppingListDAO.CreateShoppingListInvitation(shoppingListId, user.Id);
        }

        public void AcceptShoppingListInvitation(Invitation invitation)
        {
            _shoppingListDAO.AcceptShoppingListInvitation(invitation);
        }

        public async Task<IEnumerable<Invitation>> GetInvitationsByUserIdAsync(int userId)
        {
            IEnumerable<Invitation> invitations = await _shoppingListDAO.GetInvitationsByUserIdAsync(userId);
            return invitations;

        }

        /* Business logic helpers */
        private bool ShoppingListExists(int shoppingListId)
        {
            ShoppingList shoppingList = _shoppingListDAO.GetShoppingListByShoppingListId(shoppingListId);
            if (shoppingList == null)
            {
                return false;
            }
            return true;
        }

        private bool HasUser(ShoppingListDTO shoppingListDTO)
        {
            if (shoppingListDTO.Owner == null)
            {
                throw new UserException("Indkøbslisten skal have en ejer...");
            }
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
                throw new InvalidInputException("Email er ugyldig...");
            }
        }
    }
}
