using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using UnitConver.Services;

namespace UnitConver.Pages;

public class IndexModel : PageModel
{
    private readonly ILogger<IndexModel> _logger;
    private readonly UnitConverterService _converter;

    public IndexModel(ILogger<IndexModel> logger, UnitConverterService converter)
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
    public IEnumerable<string> Units => _converter.GetLengthUnits();
    
    public void OnPost()
    {
        Result = _converter.ConvertLength(Value, FromUnit, ToUnit);
    }
    public void OnGet()
    {
        
    }

}
