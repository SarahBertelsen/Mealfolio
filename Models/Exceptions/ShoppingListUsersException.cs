using System;
using System.Collections.Generic;
using System.Text;

namespace Mealfolio.Models.Exceptions
{
    public class ShoppingListUsersException : Exception
    {
        public ShoppingListUsersException(string message) : base(message)
        {
            
        }
    }
}
