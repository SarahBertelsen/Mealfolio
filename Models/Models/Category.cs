using System;
using System.Collections.Generic;
using System.Text;

namespace Mealfolio.Models.Models
{
	public enum Category
	{
		Produce,
		Greens,
		Deli,
	}

	public static class CategoryExtensions
	{
		public static string ToDisplayString(this Category category)
		{
			return category switch
			{
				Category.Produce => "Produce",
				Category.Greens => "Greens",
				Category.Deli => "Deli",
				_ => throw new ArgumentOutOfRangeException(nameof(category), category, null)
			};
		}

		public static Category FromString(string categoryString)
		{
			return categoryString switch
			{
				"Produce" => Category.Produce,
				"Greens" => Category.Greens,
				"Deli" => Category.Deli,
				_ => throw new ArgumentException($"Invalid category string: {categoryString}", nameof(categoryString))
			};
        }
    }
}
