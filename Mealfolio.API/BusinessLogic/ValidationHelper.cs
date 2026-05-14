using Mealfolio.Models.Exceptions;

namespace Mealfolio.API.BusinessLogic
{
    public static class ValidationHelper
    {
        public static bool IsValidNameUsers(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new InvalidInputException("Navnet må ikke være tomt...");
            }
            if (!name.All(c => char.IsLetter(c) || char.IsWhiteSpace(c)))
            {
                throw new InvalidInputException("Navnet indeholder ugyldige tegn... Indtast kun bogstaver.");
            }
            return true;
        }

        public static bool IsValidNameProductAndList(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new InvalidInputException("Navnet må ikke være tomt...");
            }
            return true;
        }
    }
}
