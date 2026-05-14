using System;
using System.Collections.Generic;
using System.Text;

namespace Mealfolio.Models.Exceptions
{
    public class ShoppingListInvitationException : Exception
    {
        public ShoppingListInvitationException(string message, Exception ex) : base(message, ex)
        {
            
        }
        public ShoppingListInvitationException(string message) : base(message)
        {

        }
    }
}
