using System;
using System.Collections.Generic;
using System.Text;

namespace Mealfolio.Models.Models
{
    public enum Role
    {
        Admin,
        PremiumUser,
        RegUser
    }

    public static class RoleExtensions
    {
        public static string ToString(this Role role)
        {
            return role switch
            {
                Role.Admin => "Admin",
                Role.PremiumUser => "PremUser",
                Role.RegUser => "RegUser",
                _ => throw new ArgumentOutOfRangeException(nameof(role), $"Not expected role value: {role}"),
            };
        }
        public static Role FromString(string roleString)
        {
            return roleString switch
            {
                "Admin" => Role.Admin,
                "PremUser" => Role.PremiumUser,
                "RegUser" => Role.RegUser,
                _ => throw new ArgumentOutOfRangeException(nameof(roleString), $"Not expected role string: {roleString}"),
            };
        }
    }
}