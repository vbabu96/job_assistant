using JobAssistantApi.Services;
using JobAssistantApi.Tests.Helpers;

namespace JobAssistantApi.Tests.Services;

public class DocumentParserServiceTests
{
    private readonly DocumentParserService _sut = new();

    [Fact]
    public void ExtractText_UnsupportedExtension_ThrowsNotSupportedException()
    {
        var file = FormFileHelper.Create("hello"u8.ToArray(), "resume.txt");

        var act = () => _sut.ExtractText(file);

        Assert.Throws<NotSupportedException>(act);
    }

    [Theory]
    [InlineData(".TXT")]
    [InlineData(".doc")]
    [InlineData(".png")]
    public void ExtractText_VariousUnsupportedExtensions_ThrowsNotSupportedException(string ext)
    {
        var file = FormFileHelper.Create("hello"u8.ToArray(), $"resume{ext}");

        Assert.Throws<NotSupportedException>(() => _sut.ExtractText(file));
    }

    [Fact]
    public void ExtractText_ValidDocx_ReturnsText()
    {
        var file = FormFileHelper.CreateDocx("Software Engineer with 5 years experience");

        var result = _sut.ExtractText(file);

        Assert.Contains("Software Engineer", result);
    }

    [Fact]
    public void ExtractText_EmptyDocx_ReturnsEmptyString()
    {
        var file = FormFileHelper.CreateDocx(string.Empty);

        var result = _sut.ExtractText(file);

        Assert.Equal(string.Empty, result);
    }
}
