using System;
using System.Collections.Generic;
using System.Text;
using Dapper;
using Mealfolio.Models.Models;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace Mealfolio.DataAccess.DataAccess
{
	public class UserDB : IUserDAO
	{
		//Lokal database forbindelse
		private readonly string _connectionString;

		public UserDB(IConfiguration configuration)
		{
			_connectionString = configuration.GetConnectionString("DefaultConnection");
		}

		public UserDB(string connectionString)
		{
			_connectionString = connectionString;
		}

		public User CreateNewUser(User user)
		{
			string convertedRole = user.Role.ToString();
			//OUTPUT INSERTED.* makes sure SQL returns the inserted row, that Dapper needs to map
			string queryString = "INSERT INTO Users (FName, LName, Mail, Phone, Role) OUTPUT INSERTED.* VALUES (@FName, @LName, @Mail, @Phone, @Role)";
			using (SqlConnection con = new SqlConnection(_connectionString))
			{
				//QuerySingle tells Dapper to map the returned result directly to a User object
				return con.QuerySingle<User>(queryString, new
				{
					FName = user.FName,
					LName = user.LName,
					Mail = user.Mail,
					Phone = user.Phone,
					Role = convertedRole,
				});
			}
		}

        public void DeleteUserById(int id)
        {
            string deleteInvitationsQuery = "DELETE FROM ShoppingListInvitations WHERE UserId = @id";
            string deleteShoppingListUsersQuery = "DELETE FROM ShoppingListUsers WHERE UserId = @id";
            string deleteUserQuery = "DELETE FROM Users WHERE Id = @id";

            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                con.Open();
                using (SqlTransaction transaction = con.BeginTransaction(System.Data.IsolationLevel.ReadUncommitted))
                {
                    try
                    {
                        con.Execute(deleteInvitationsQuery, new { id }, transaction);
                        con.Execute(deleteShoppingListUsersQuery, new { id }, transaction);
                        con.Execute(deleteUserQuery, new { id }, transaction);
                        transaction.Commit();
                    }
                    catch (Exception)
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        /* Two possible returns:
         * A User object (if the id matches a user)
         * Null (if there is found no match on the id)
         */
        public User? GetUserById(int id)
		{
			string queryString = "SELECT Id, FName, LName, Mail, Phone, Role FROM Users where Id = @id";
			using (SqlConnection con = new SqlConnection(_connectionString))
			{
				return con.QueryFirstOrDefault<User>(queryString, new { id });
			}
		}

		public void UpdateUser(User user)
		{
			string queryString = "UPDATE Users SET FName = @fName, LName = @lName, Mail = @mail, Phone = @phone, Role = @role WHERE Id = @id";
			using (SqlConnection con = new SqlConnection(_connectionString))
			{
				con.Execute(queryString, user);
			}
		}

		public User? GetUserByMail(string mail)
		{
			string queryString = "SELECT Id, FName, LName, Mail, Phone, Role FROM Users where Mail = @mail";
			using (SqlConnection con = new SqlConnection(_connectionString))
			{
				return con.QueryFirstOrDefault<User>(queryString, new { mail });
			}
		}

		public int GetListCountByUserId(int userId)
		{
			string queryString = "SELECT COUNT(*) FROM ShoppingListUsers WHERE UserId = @userId";
			using (SqlConnection con = new SqlConnection(_connectionString))
			{
				return con.ExecuteScalar<int>(queryString, new { userId });
			}
		}
		public IEnumerable<User> getAllUsers()
		{
			string queryString = "SELECT Id, FName, LName, Mail, Phone, Role FROM Users";
            using (SqlConnection con = new SqlConnection(_connectionString))
			{
                return con.Query<User>(queryString);
            }
        }
	}
}
