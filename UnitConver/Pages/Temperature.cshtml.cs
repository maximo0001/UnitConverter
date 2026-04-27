using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using UnitConver.Services;

namespace UnitConver.Pages
{
    public class Temperature : PageModel
    {
        private readonly ILogger<Temperature> _logger;
        private readonly UnitConverterService _converter;
        public Temperature(ILogger<Temperature> logger, UnitConverterService converter)
        {
            _logger = logger;
            _converter = converter;
        }

        [BindProperty]
        public double Value { get; set; }
        [BindProperty]
        public string FromUnit { get; set; }
        [BindProperty]
        public string ToUnit { get; set; }
        public double? Result { get; set;}
        public IEnumerable<string> Units => _converter.GetTemperatureUnits();
        
        
        public void OnPost()
        {
            Result = _converter.ConvertTemperature(Value, FromUnit, ToUnit);
        }
        public void OnGet()
        {
        
        }
    }
}