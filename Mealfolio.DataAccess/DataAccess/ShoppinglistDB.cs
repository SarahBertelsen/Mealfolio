using System;
using System.Collections.Generic;
using System.Text;
using Dapper;
using Mealfolio.Models.Models;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Mealfolio.Models.Exceptions;

namespace Mealfolio.DataAccess.DataAccess
{
    public class ShoppingListDB : IShoppingListDAO
    {
        //Lokal database forbindelse
        private readonly string _connectionString;
        private readonly IUserDAO _userDAO;
        private readonly IOrderlineDAO _orderlineDAO;

        public ShoppingListDB(IConfiguration configuration, IUserDAO userDAO, IOrderlineDAO orderlineDAO)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
            _userDAO = userDAO;
            _orderlineDAO = orderlineDAO;
        }
        public ShoppingListDB(string connectionString, IUserDAO userDAO)
        {
            _connectionString = connectionString;
            _userDAO = userDAO;
        }
        // Bruges i PostOderlineToShoppingListTest
        public ShoppingListDB(string connectionString, IUserDAO userDAO, IOrderlineDAO orderlineDAO)
        {
            _connectionString = connectionString;
            _userDAO = userDAO;
            _orderlineDAO = orderlineDAO;
        }

        public void CreateNewShoppingList(string name, int ownerId)
        {
            string createShoppingListQuery = "INSERT INTO ShoppingLists (Name, OwnerId) OUTPUT INSERTED.* VALUES (@name, @ownerId)";
            string createShoppingListUsersQuery = "INSERT INTO ShoppingListUsers (ListId, UserId) VALUES (@listId, @userId)";
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                con.Open();
                using (SqlTransaction transaction = con.BeginTransaction())
                {
                    try
                    {
                        ShoppingList createdList = con.QuerySingle<ShoppingList>(createShoppingListQuery, new { name, ownerId, }, transaction);

                        con.Execute(createShoppingListUsersQuery, new { listId = createdList.Id, userId = ownerId }, transaction);
                        transaction.Commit();
                    }
                    catch (Exception)
                    {
                        transaction.Rollback();
                        throw new ShoppingListCreationException("Kunne ikke oprette indkøbslisten i databasen.");
                    }
                }
            }
        }

        public IEnumerable<ShoppingList> GetAllShoppingListsByUserId(int userId)
        {
            string queryString = "SELECT ListId FROM ShoppingListUsers WHERE UserId = @userId";
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                List<int> listIds = con.Query<int>(queryString, new { userId }).ToList();
                List<ShoppingList> shoppingLists = new List<ShoppingList>();
                foreach (int listId in listIds)
                {
                    ShoppingList? shoppingList = GetShoppingListByShoppingListId(listId);
                    if (shoppingList != null)
                    {
                        shoppingLists.Add(shoppingList);
                    }
                }
                return shoppingLists;
            }
        }
        public ShoppingList GetShoppingListByShoppingListId(int shoppingListId)
        {
            string getListNameAndOwnerIdQuery = "SELECT Name, OwnerId FROM ShoppingLists WHERE Id = @shoppingListId";

            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                ShoppingListRow row = con.QuerySingle<ShoppingListRow>(
                    getListNameAndOwnerIdQuery,
                    new { shoppingListId }
                    );


                string? name = row.Name;
                int ownerId = row.OwnerId;
                User? owner = _userDAO.GetUserById(ownerId);
                if (owner == null)
                    throw new UserException("Ejeren af indkøbslisten findes ikke i databasen...");

                IEnumerable<Orderline> orderlines = _orderlineDAO.GetOrderlinesByShoppingListId(shoppingListId);

                ShoppingList shoppingList = new ShoppingList(shoppingListId, name, owner, orderlines);
                return shoppingList;

            }
        }

        /* Orderlines */
        public void AddOrderlineToShoppingList(int shoppingListId, Orderline orderLine)
        {
            string createOrderlineQuery = "INSERT INTO Orderlines (ProductId, Qty) OUTPUT INSERTED.Id VALUES (@ProductId, @Qty)";
            string createJoinQuery = "INSERT INTO ShoppingListOrderlines (ListId, OrderlineId) VALUES (@listId, @orderlineId)";
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                con.Open();
                using (SqlTransaction transaction = con.BeginTransaction(System.Data.IsolationLevel.ReadUncommitted))
                {
                    try
                    {
                        if (orderLine.Product.Id == null)
                            throw new OrderlineException("Produktet mangler et gyldigt id...");

                        int newId = con.QuerySingle<int>(createOrderlineQuery, new { ProductId = orderLine.Product.Id, Qty = orderLine.Qty }, transaction);
                        con.Execute(createJoinQuery, new { listId = shoppingListId, orderlineId = newId }, transaction);
                        transaction.Commit();
                    }
                    catch (Exception)
                    {
                        transaction.Rollback();
                        throw new OrderlineException("Noget gik galt med at oprette en orderline på listen...");
                    }
                }
            }
        }

        /* Gammel metode, som brugte 2 forskellige forbindelse (1 fra OrderlineDB og 1 fra ShoppingListDB) og en TransactionScope, som ikke er optimal. 
         * Den nye metode ovenfor bruger kun én forbindelse og en SqlTransaction, som er mere effektivt. */
        //public void AddOrderlineToShoppingList(int shoppingListId, Orderline orderLine)
        //{
        //    string createOrderLineQuery = "INSERT INTO ShoppingListOrderlines (ListId, OrderlineId) VALUES (@listId, @orderlineId)";
        //    using (TransactionScope scope = new TransactionScope())
        //    {
        //         Create the orderline in the DB and use the generated id for the join table
        //        Orderline created = _orderlineDAO.CreateOrderline(orderLine.Product, (int)orderLine.Qty);
        //        if (created == null || created.Id < 0)
        //        {
        //            throw new OrderlineShoppingListConnectionException("Failed to create orderline or invalid generated id.");
        //        }
        //        using (SqlConnection con = new SqlConnection(_connectionString))
        //        {
        //            con.Execute(createOrderLineQuery, new { listId = shoppingListId, orderlineId = created.Id });
        //        }
        //        scope.Complete();
        //    }
        //}

        public void DeleteOrderlineFromShoppingList(int orderlineId)
        {
            string deleteShoppingListOLQuery = "DELETE FROM ShoppingListOrderlines WHERE OrderlineId = @orderlineId";
            string deleteOLQuery = "DELETE FROM Orderlines WHERE Id = @orderlineId";

            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                con.Open();
                using (SqlTransaction transaction = con.BeginTransaction(System.Data.IsolationLevel.ReadUncommitted))
                {
                    try
                    {
                        con.Execute(deleteShoppingListOLQuery, new { orderlineId }, transaction);
                        int deletedRows = con.Execute(deleteOLQuery, new { orderlineId }, transaction);
                        if (deletedRows == 0){
                            throw new Exception();
                        }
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

        /*ShoppingListUsers*/
        public void AcceptShoppingListInvitation(Invitation invitation)
        {
            int maxUsers = 5;
            string readString = "SELECT COUNT(*) FROM ShoppingListUsers WHERE ListId = @shoppingListId";
            string writeString = "INSERT INTO ShoppingListUsers (ListId, UserId) VALUES (@shoppingListId, @userId)";
			string deleteString = "DELETE FROM ShoppingListInvitations WHERE ShoppingListId = @shoppingListId AND UserId = @userId";

			using (SqlConnection con = new SqlConnection(_connectionString))
            {
                con.Open();
                SqlTransaction transaction = con.BeginTransaction(System.Data.IsolationLevel.ReadUncommitted);

                try
                {
                    int read1 = con.ExecuteScalar<int>(readString, new { shoppingListId = invitation.ShoppingList.Id}, transaction);
                    if (read1 < maxUsers)
                    {
                        con.Execute(writeString, new { shoppingListId = invitation.ShoppingList.Id, userId = invitation.User.Id}, transaction);
                    }
                    int read2 = con.ExecuteScalar<int>(readString, new { shoppingListId = invitation.ShoppingList.Id }, transaction);
                    if (read2 > maxUsers)
                    {
                        throw new ShoppingListUsersException("Indkøbslisten er fuld og der kan ikke tilføjes flere brugere.");
                    }
                    else
                    {
						con.Execute(deleteString, new { shoppingListId = invitation.ShoppingList.Id, userId = invitation.User.Id }, transaction);
						transaction.Commit();
                    }
                }
                catch (ShoppingListUsersException)
                {
                    transaction.Rollback();
                    throw;
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    throw;
                    //throw new DatabaseException("Noget gik galt i transaktionen med at tilføje en bruger til listen. Prøv igen.");
                }
            }
        }

        //Invitations
        public void CreateShoppingListInvitation(int listId, int userId)
        {
            string queryString = "INSERT INTO ShoppingListInvitations (ShoppingListId, UserId) VALUES (@listId, @userId)";
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                con.Execute(queryString, new { listId, userId });
            }
        }
        public void DeleteShoppingListInvitation(int listId, int userId)
        {
            string queryString = "DELETE FROM ShoppingListInvitations WHERE ShoppingListId = @listId AND UserId = @userId";
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                con.Execute(queryString, new { listId, userId });
            }
        }

        public bool InvitationExists(int shoppingListId, int userId)
        {
            string queryString = "SELECT COUNT(*) FROM ShoppingListInvitations WHERE ShoppingListId = @shoppingListId AND UserId = @userId";
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                return con.ExecuteScalar<int>(queryString, new { shoppingListId, userId }) > 0;
            }
        }

        public async Task<IEnumerable<Invitation>> GetInvitationsByUserIdAsync(int userId)
        {
            string queryString = "SELECT Id, ShoppingListId, UserId FROM ShoppingListInvitations WHERE UserId = @userId";
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                List<Invitation> invitations = new List<Invitation>();
                IEnumerable<InvitationRow> invitationRows = (await con.QueryAsync<InvitationRow>(queryString, new { userId })).ToList();
                foreach (InvitationRow invitationRow in invitationRows)
                {
                    ShoppingList shoppingList = GetShoppingListByShoppingListId(invitationRow.ShoppingListId);
                    User user = _userDAO.GetUserById(invitationRow.UserId);
                    Invitation invitation = new Invitation(invitationRow.Id, shoppingList, user);
                    invitations.Add(invitation);
                }
                return invitations;

            }
        }
        /* ShoppingListRow is only used to help dapper pull 2 pieces of data at once in GetShoppingListByShoppingListId*/
        private class ShoppingListRow
        {
            public string? Name { get; set; }
            public int OwnerId { get; set; }
        }

        private class InvitationRow()
        {
            public int Id { get; set; }
            public int ShoppingListId { get; set; }
            public int UserId { get; set; }
        }

    }
}
