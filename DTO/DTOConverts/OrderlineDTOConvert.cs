using Mealfolio.DTOs.DTOs;
using Mealfolio.Models.Models;
using Mealfolio.Models.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;


namespace Mealfolio.DTOs.DTOConverts
{
    public static class OrderlineDTOConvert
    {
        public static OrderlineDTO? GetOrderlineDTO(Orderline orderline)
        {
           OrderlineDTO? orderlineDTO = null;
            if (orderline != null)
            {
                orderlineDTO = new OrderlineDTO
                {
                    Id = orderline.Id,
                    Qty = orderline.Qty,
                    ProductDTO = ProductDTOConvert.GetProductDTO(orderline.Product)
                };
            }
            return orderlineDTO;
        }

        public static IEnumerable<OrderlineDTO> GetOrderlineDTOs(IEnumerable<Orderline> orderlines)
        {
            List<OrderlineDTO> orderlineDTOs = new List<OrderlineDTO>();
            foreach (Orderline orderline in orderlines)
            {
                OrderlineDTO? orderlineDTO = GetOrderlineDTO(orderline);
                if (orderlineDTO != null)
                {
                    orderlineDTOs.Add(orderlineDTO);
                }
            }
            return orderlineDTOs;
        }

		public static Orderline? GetOrderline(OrderlineDTO? orderlineDTO)
		{
			if (orderlineDTO == null)
                throw new OrderlineException("OrderlineDTO kan ikke være null...");

			Orderline orderline = new Orderline
			{
				Id = orderlineDTO.Id,
				Qty = orderlineDTO.Qty,
				Product = ProductDTOConvert.GetProduct(orderlineDTO.ProductDTO)
			};
			return orderline;
		}
	}
}
