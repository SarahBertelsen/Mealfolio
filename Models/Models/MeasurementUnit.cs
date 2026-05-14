using System;
using System.Collections.Generic;
using System.Text;

namespace Mealfolio.Models.Models
{
    public enum MeasurementUnit
    {
        Grams,
        Millilitres,
        Pieces
    }

    public static class MeasurementExtensions
    {
        public static string ToDisplayString(this MeasurementUnit measurementUnit)
        {
            return measurementUnit switch
            {
                MeasurementUnit.Grams => "Grams",
                MeasurementUnit.Millilitres => "Millilitres",
                MeasurementUnit.Pieces => "Pieces",
                _ => throw new ArgumentOutOfRangeException(nameof(measurementUnit), measurementUnit, null)
            };
        }
        public static MeasurementUnit FromString(string measurementUnitString)
        {
            return measurementUnitString switch
            {
                "Grams" => MeasurementUnit.Grams,
                "Millilitres" => MeasurementUnit.Millilitres,
                "Pieces" => MeasurementUnit.Pieces,
                _ => throw new ArgumentException($"Invalid measurement unit string: {measurementUnitString}", nameof(measurementUnitString))
            };
        }
    }
}
