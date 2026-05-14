using System;
using System.Collections.Generic;
using System.Text;

namespace Mealfolio.Models.Exceptions
{
    public class DatabaseException : Exception
    {
        public DatabaseException(string message) : base(message)
        {
            
        }
    }
}
