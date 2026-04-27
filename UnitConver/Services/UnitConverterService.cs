using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Microsoft.VisualBasic;

namespace UnitConver.Services
{
    public class UnitConverterService
    {
        private readonly Dictionary<string, double> _lengthFactors = new()
        {
            {"mm", 0.001},
            {"cm", 0.01},
            {"m", 1},
            {"km", 1000},
            {"inch", 0.0254},
            {"yard", 0.9144},
            {"mile", 1609.34}
        };

        private readonly Dictionary<string, double> _weightFactors = new()
        {
          {"mg", 0.000001},  
          {"g", 0.001},  
          {"kg", 1},  
          {"pound", 0.453592},  
          {"ounce", 0.0283495},  
        };
        
        private static readonly Dictionary<string, Func<double, double>> toKelvin = new()
        {
          { "celsius", v => v + 273.15},
          { "farenheit", v => (v - 32)* 5.0 / 9.0 + 273.15 },
          { "kelvin", v => v }
        };
        private static readonly Dictionary<string, Func<double, double>> fromKelvin = new()
        {
          { "celsius", v => v - 273.15},
          { "farenheit", v => v * 9.0 / 5.0 - 459.67 },
          { "kelvin", v => v }
        };
        private static readonly IEnumerable<string> TemperatureUnits =
        [
            "celsius",
            "farenheit",
            "kelvin"
        ];
        public double ConvertLength(double value, string from, string to)
        {
            double valueInMeters = value * _lengthFactors[from];
            
            return valueInMeters / _lengthFactors[to]; 
        }

        public double ConvertWeight(double value, string from, string to)
        {
            double valueInKilograms = value * _weightFactors[from];
            return valueInKilograms / _weightFactors[to];
        }
        public double ConvertTemperature(double value, string from, string to)
        {
            double kelvin = toKelvin[from](value);
            return fromKelvin[to](kelvin);
        }        
        public IEnumerable<string> GetLengthUnits()
        {
            return _lengthFactors.Keys;
        }

        public IEnumerable<string> GetWeightUnits()
        {
            return _weightFactors.Keys;
        }

        public IEnumerable<string> GetTemperatureUnits()
        {
            return TemperatureUnits;
        }
    }
}
