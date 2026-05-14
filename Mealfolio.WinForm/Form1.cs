using Mealfolio.Models.Models;
using Mealfolio.APIClient.ApiAccess;
namespace Mealfolio.WinForm
{
    public partial class Form1 : Form
    {
        private readonly IUserDAO _userDAO;

        public Form1()
        {
            InitializeComponent();
            _userDAO = new UserDB();
        }

        public User Get(int Id)
        {
            return _userDAO.Get(Id);
        }

        public User Post(User user)
        {
            return _userDAO.Post(user);
        }

        public void Put(User user)
        {
            _userDAO.Put(user);
        }

        public void Delete(int Id)
        {
            _userDAO.Delete(Id);
        }
    }
}
