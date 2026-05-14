using Mealfolio.DTOs.DTOs;
using Mealfolio.Models.Exceptions;
using Mealfolio.Models.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mealfolio.DTOs.DTOConverts
{
    public static class ShoppingListDTOConvert
    {
        public static ShoppingListDTO? GetShoppingListDTO(ShoppingList shoppingList)
        {
            ShoppingListDTO? shoppingListDTO = null;
            if (shoppingList != null)
            {
                shoppingListDTO = new ShoppingListDTO
                (
                    shoppingList.Id,
                    shoppingList.Name,
                    UserDTOConvert.GetUserDTO(shoppingList.Owner),
                    OrderlineDTOConvert.GetOrderlineDTOs(shoppingList.Orderlines)
                );
            }
            return shoppingListDTO;
        }

        public static IEnumerable<ShoppingListDTO> GetShoppingListDTOs(IEnumerable<ShoppingList> shoppingLists)
        {
            List<ShoppingListDTO> shoppingListDTOs = new List<ShoppingListDTO>();
            foreach (ShoppingList shoppingList in shoppingLists)
            {
                ShoppingListDTO? shoppingListDTO = GetShoppingListDTO(shoppingList);
                if (shoppingListDTO != null)
                {
                    shoppingListDTOs.Add(shoppingListDTO);
                }
            }
            return shoppingListDTOs;
        }

        public static ShoppingList GetShoppingList(ShoppingListDTO shoppingListDTO)
        {
            User owner = UserDTOConvert.GetUser(shoppingListDTO.Owner);
            if (owner == null)
                throw new UserException("Der er ingen ejer af denne liste...");

            List<Orderline> orderlines = new List<Orderline>();
            if(shoppingListDTO.Orderlines != null)
            {
                foreach(OrderlineDTO orderlineDTO in shoppingListDTO.Orderlines)
                {
                    orderlines.Add(OrderlineDTOConvert.GetOrderline(orderlineDTO));
                }
            }
            return new ShoppingList(shoppingListDTO.Id, shoppingListDTO.Name, owner, orderlines);
        }
    }
}
