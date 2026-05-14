using System;
using System.Collections.Generic;
using System.Text;

namespace Mealfolio.Models.Models
{
	public class Product
	{
		public Product() { }

		public Product(int? inId, string inName, Category? inCategory, MeasurementUnit? inMeasurementUnit, decimal? inPrice, int? inAvgDuration)
		{
			Id = inId;
			Name = inName;
			Category = inCategory;
			MeasurementUnit = inMeasurementUnit;
			Price = inPrice;
			AvgDuration = inAvgDuration;
		}

		public Product(int? inId, string inName, string? inCategory, string inMeasurementUnit, decimal inPrice, int inAvgDuration)
		{
			Id = inId;
			Name = inName;
			Category = CategoryExtensions.FromString(inCategory);
			MeasurementUnit = MeasurementExtensions.FromString(inMeasurementUnit);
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
