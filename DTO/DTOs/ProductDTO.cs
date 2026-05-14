using Mealfolio.Models.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mealfolio.DTOs.DTOs
{
	public class ProductDTO
	{
		public ProductDTO() { }

		public ProductDTO(int? inId, string inName, Category? inCategory, MeasurementUnit? inMeasurementUnit, Decimal? inPrice, int? inAvgDuration)
		{
			Id = inId;
			Name = inName;
			Category = inCategory;
			MeasurementUnit = inMeasurementUnit;
			Price = inPrice;
			AvgDuration = inAvgDuration;
		}

		public int? Id { get; set; }
		public string Name { get; set; }
		public Category? Category { get; set; }
		public MeasurementUnit? MeasurementUnit { get; set; }
		public decimal? Price { get; set; }
		public int? AvgDuration { get; set; }

	}
}
