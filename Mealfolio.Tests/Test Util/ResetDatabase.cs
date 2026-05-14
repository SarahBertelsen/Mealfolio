using Dapper;
using Mealfolio.DTOs.DTOs;
using Mealfolio.Models.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;
using System.Xml.Linq;

namespace Mealfolio.Tests
{
	public static class ResetDatabase
	{

        
        public const string deleteString = @"
			DELETE FROM ShoppingListInvitations;           
			DELETE FROM StockProductCopies; 
            DELETE FROM StockUsers; 
            DELETE FROM ShoppingListUsers;
            DELETE FROM ShoppingListOrderlines;
            DELETE FROM RecipesOrderlines;
            DELETE FROM FavoriteRecipes;
            DELETE FROM RecipeRatings;
            DELETE FROM Orderlines;
            DELETE FROM ProductCopies;
            DELETE FROM Recipes;
            DELETE FROM Stocks;
            DELETE FROM ShoppingLists;
            DELETE FROM Products;
            DELETE FROM Users;
			DELETE FROM AspNetUserRoles; 
			DELETE FROM AspNetUserClaims;
			DELETE FROM AspNetUserLogins;
			DELETE FROM AspNetUserTokens;
			DELETE FROM AspNetUsers; 
			DBCC CHECKIDENT ('ShoppingListInvitations', RESEED, 0);
            DBCC CHECKIDENT ('Users', RESEED, 0);
            DBCC CHECKIDENT ('ShoppingLists', RESEED, 0);
            DBCC CHECKIDENT ('Orderlines', RESEED, 0);
            DBCC CHECKIDENT ('Products', RESEED, 0);
            DBCC CHECKIDENT ('ProductCopies', RESEED, 0);
            DBCC CHECKIDENT ('Recipes', RESEED, 0);
            DBCC CHECKIDENT ('Stocks', RESEED, 0);";

		public const string insertString = @"
            INSERT INTO Users (FName, LName, Mail, Phone, Role) VALUES ('Ole', 'Olesen', 'ole@email.dk', '12345678', 'RegUser');
			INSERT INTO Users (FName, LName, Mail, Phone, Role) VALUES ('Ib', 'Ibsen', 'ib@email.dk', '87654321', 'RegUser');
			INSERT INTO Products (Name, Category, MeasurementUnits, Price, AvgDuration) VALUES ('Test Produkt', 'Produce', 'Pieces', 9.99, 7);
			INSERT INTO ShoppingLists (Name, OwnerId) VALUES ('Oles Indkøbsliste', 1);
			INSERT INTO ShoppingLists (Name, OwnerId) VALUES ('Fredagsindkøb', 1);
			INSERT INTO Orderlines (Qty, ProductId) VALUES (3, 1);
			INSERT INTO ShoppingListUsers (ListId, UserId) VALUES (1, 1);
			INSERT INTO ShoppingListUsers (ListId, UserId) VALUES (2, 1);
			INSERT INTO ShoppingListOrderlines (ListId, OrderlineId) VALUES (1, 1);
			INSERT INTO ShoppingListInvitations (ShoppingListId, UserId) VALUES (1, 2);";


		public const string _connectionString = "Server=localhost; Database=TestMealfolio; User Id=sa; Password=secret2025*; TrustServerCertificate=True";

        public static void DeleteRows()
		{
			using (SqlConnection con = new SqlConnection(_connectionString))
			{
				con.Execute(deleteString);
			}
		}
		public static void InsertTables()
		{
			using (SqlConnection con = new SqlConnection(_connectionString))
			{
				con.Execute(insertString);
			}
		}

		public static void ResetDataBase()
		{
			DeleteRows();
			InsertTables();
		}
	}
}
