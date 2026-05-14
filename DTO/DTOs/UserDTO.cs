using Mealfolio.Models.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mealfolio.DTOs.DTOs
{
    public class UserDTO
    {
        //Empty ctor for Dapper
        public UserDTO() { }

        //This ctor is used when we fetch a User from the database with an existing Id
        public UserDTO(int inId, string? inFName, string? inLName, string? inMail, string? inPhone, string? inRole)
        {
            Id = inId;
            FName = inFName;
            LName = inLName;
            Mail = inMail;
            Phone = inPhone;
            Role = RoleExtensions.FromString(inRole);

        }

        //This ctor is used when we are not fetching a User from the database and it does not
        //have an Id
        public UserDTO(string inFName, string inLName, string inMail, string inPhone, Role inRole)
        {
            FName = inFName;
            LName = inLName;
            Mail = inMail;
            Phone = inPhone;
            Role = inRole;
        }


        public int Id { get; set; }
        public string? FName { get; set; }
        public string? LName { get; set; }
        public string? Mail { get; set; }
        public string? Phone { get; set; }
        public Role Role { get; set; }
    }
}