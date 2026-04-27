using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using UnitConver.Services;

namespace UnitConver.Pages
{
    public class Weight : PageModel
    {
        private readonly UnitConverterService _converter;
        private readonly ILogger<Weight> _logger;

        public Weight(ILogger<Weight> logger, UnitConverterService converter)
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
        
        public double? Result { get; set; }
        public IEnumerable<string> Units() => _converter.GetWeightUnits();


        public void OnPost()
        {
            Result = _converter.ConvertWeight(Value, FromUnit, ToUnit);
        }
    }
}