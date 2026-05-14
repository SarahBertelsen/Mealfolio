using Mealfolio.DTOs.DTOs;
using Mealfolio.Models.Exceptions;
using Mealfolio.Models.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mealfolio.DTOs.DTOConverts
{
    public static class UserDTOConvert
    {
        public static UserDTO? GetUserDTO(User user)
        {
            UserDTO? userDTO = null;
            if (user != null)
            {
                userDTO = new UserDTO
                {
                    Id = user.Id,
                    FName = user.FName,
                    LName = user.LName,
                    Mail = user.Mail,
                    Phone = user.Phone,
                    Role = user.Role,
                };
            }
            return userDTO;
        }

        public static IEnumerable<UserDTO> GetUserDTOs(IEnumerable<User> users)
        {
            List<UserDTO> userDTOs = new List<UserDTO>();
            foreach (User user in users)
            {
                UserDTO? userDTO = GetUserDTO(user);
                if (userDTO != null)
                {
                    userDTOs.Add(userDTO);
                }
            }
            return userDTOs;
        }

        public static User GetUser(UserDTO userDTO)
        {
            if(userDTO == null)
                throw new UserException("Brugeren kunne ikke konverteres, da den var null.");

            User user = new User
            {
                Id = userDTO.Id,
                FName = userDTO.FName,
                LName = userDTO.LName,
                Mail = userDTO.Mail,
                Phone = userDTO.Phone,
                Role = userDTO.Role,
            };
            return user;
        }
    }
}
