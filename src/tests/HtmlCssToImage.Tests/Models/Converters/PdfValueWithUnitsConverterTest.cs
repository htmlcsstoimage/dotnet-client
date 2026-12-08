using System.Text.Json;
using System.Text.Json.Serialization;
using HtmlCssToImage.Models;
using HtmlCssToImage.Models.Converters;

namespace HtmlCssToImage.Tests.Models.Converters;

public class PdfValueWithUnitsConverterTest
{
    private readonly JsonSerializerOptions _jsonOptions = JsonContext.Default.Options;

    [Theory]
    [ClassData<PdfValueWithUnitsTestData>]
    public void Read_ValidStringValue_ReturnsExpectedPdfValueWithUnits(string input, decimal expectedValue, PdfUnit expectedUnit)
    {
        var json = $"\"{input}\"";

        var result = JsonSerializer.Deserialize<PdfValueWithUnits>(json, _jsonOptions);
        Assert.Equal(expectedValue, result.Value);
        Assert.Equal(expectedUnit, result.Unit);
    }


    [Theory]
    [InlineData("\"12.34xyz\"")]
    [InlineData("\"abc%\"")]
    [InlineData("\"123\"")]
    [InlineData("\"\"")]
    public void Read_InvalidStringFormat_ThrowsJsonException(string input)
    {
        // Act & Assert
        Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<PdfValueWithUnits>(input, _jsonOptions));
    }

    [Theory]
    [ClassData<PdfValueWithUnitsTestData>]
    public void Write_ValidPdfValueWithUnits_WritesExpectedJson(string expectedJson, decimal value, PdfUnit unit)
    {

        PdfValueWithUnits pdfValue = new PdfValueWithUnits(value, unit);


        var result = JsonSerializer.Serialize(pdfValue, _jsonOptions);


        Assert.Equal($"\"{expectedJson}\"", result);
    }


    [Fact]
    public void Write_LargeDecimalValue_TruncatesToExpectedLength()
    {
        var value = new PdfValueWithUnits(1234567890.123456789m, PdfUnit.PIXELS);

        var result = JsonSerializer.Serialize(value, _jsonOptions);

        Assert.Equal("\"1234567890.1235px\"", result); // Truncated value with unit appended
    }


}