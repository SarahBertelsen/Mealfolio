using Mealfolio.DTOs.DTOs;
using Mealfolio.Models.Exceptions;
using Mealfolio.Models.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mealfolio.DTOs.DTOConverts
{
	public static class ProductDTOConvert
	{
		public static ProductDTO? GetProductDTO(Product product)
		{
			ProductDTO? productDTO = null;
			if (product != null)
			{
				productDTO = new ProductDTO
				{
					Id = product.Id,
					Name = product.Name,
					Category = product.Category,
					MeasurementUnit = product.MeasurementUnit,
					Price = product.Price,
					AvgDuration = product.AvgDuration,
				};
			}
			return productDTO;
		}

		public static IEnumerable<ProductDTO> GetProductDTOs(IEnumerable<Product> products)
		{
			List<ProductDTO> productDTOs = new List<ProductDTO>();
			foreach (Product product in products)
			{
				ProductDTO? productDTO = GetProductDTO(product);
				if (productDTO != null)
				{
					productDTOs.Add(productDTO);
				}
			}
			return productDTOs;
		}

		public static Product GetProduct(ProductDTO productDTO)
		{
			if(productDTO == null)
				throw new ProductException("ProductDTO kan ikke være null...");

			Product product = new Product(productDTO.Id, productDTO.Name, productDTO.Category, productDTO.MeasurementUnit, productDTO.Price, productDTO.AvgDuration);
			return product;
		}
	}
}
