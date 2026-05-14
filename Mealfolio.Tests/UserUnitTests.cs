using Mealfolio.DataAccess.DataAccess;
using Mealfolio.Models.Models;
using Moq;

namespace Mealfolio.Tests
{
    public class UserUnitTests
    {
        private readonly Mock<IShoppingListDAO> _shoppingListDAOMock;
        private readonly Mock<IUserDAO> _userDAOMock;
        private readonly IUserDAO _userDAO;
		private const string TEST_DATABASE_CONNECTION_STRING = "Server=localhost;Database=TestMealfolio;User Id=sa;Password=secret2025*;TrustServerCertificate=True;";

		public UserUnitTests()
        {
            _shoppingListDAOMock = new Mock<IShoppingListDAO>();
            _userDAOMock = new Mock<IUserDAO>();
            _userDAO = new UserDB(TEST_DATABASE_CONNECTION_STRING);
        }

        /* Test for GetUserByMail i IUserDAO
        * Vi bruger Moq til at mocke IUserDAO og teste GetUserByMail metoden,
        * både for når brugeren ikke findes og når den findes.
        * .Setup styrer hvad der skal returneres, når GetUserByMail kaldes med en specifik mail.
        * .Returns simulerer scenariet hvor brugeren ikke findes,
        * og vi kan derefter teste hvordan vores kode håndterer dette tilfælde.
        * */
        [Fact]
        public void GetUserByMailReturnsNullWhenUserDoesNotExist()
        {
            ////Arrange
            //_userDAOMock
            //    .Setup(dao => dao.GetUserByMail("ikkeeksisterende@mail.com"))
            //    .Returns((User?)null);

            ////Act
            //User? result = _userDAOMock.Object.GetUserByMail("ikkeeksisterende@mail.com");

            ////Assert
            //Assert.Null(result);

            //Act
            User? result = _userDAO.GetUserByMail("ikkeeksisterende@mail.com");

            // Assert
            Assert.Null(result);

        }

        [Fact]
        public void GetUserByMailReturnsUserWhenUserExists()
        {
            //Arrange
            String expectedMail = "ole@email.dk";

			//Act
			User? result = _userDAO.GetUserByMail(expectedMail);

            //Assert
            Assert.Equal(expectedMail, result.Mail);
        }
    }
}
