using HtmlCssToImage.Models;

namespace HtmlCssToImage.Tests.Models.Converters;

public sealed class PdfValueWithUnitsTestData : TheoryData<string, decimal, PdfUnit>
{
    public PdfValueWithUnitsTestData()
    {
        Add("12.34px", 12.34m, PdfUnit.PIXELS);
        Add("50%", 50m, PdfUnit.PERCENTAGE);
        Add("5.2cm", 5.2m, PdfUnit.CENTIMETERS);
        Add("4.56in", 4.56m, PdfUnit.INCHES);
        Add("100mm", 100m, PdfUnit.MILLIMETERS);
        Add("72.5pt", 72.5m, PdfUnit.POINTS);
    }
}
