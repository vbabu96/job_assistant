using System.Text;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using JobAssistantApi.Services.Interfaces;
using UglyToad.PdfPig;

namespace JobAssistantApi.Services;

public class DocumentParserService : IDocumentParser
{
    private static readonly HashSet<string> SupportedExtensions = [".pdf", ".docx"];

    public string ExtractText(IFormFile file)
    {
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();

        return ext switch
        {
            ".pdf" => ExtractFromPdf(file),
            ".docx" => ExtractFromDocx(file),
            _ => throw new NotSupportedException(
                $"'{ext}' is not supported. Please upload a PDF or DOCX file.")
        };
    }

    private static string ExtractFromPdf(IFormFile file)
    {
        using var stream = file.OpenReadStream();
        using var pdf = PdfDocument.Open(stream);
        var sb = new StringBuilder();
        foreach (var page in pdf.GetPages())
            sb.AppendLine(page.Text);
        return sb.ToString().Trim();
    }

    private static string ExtractFromDocx(IFormFile file)
    {
        using var stream = file.OpenReadStream();
        using var doc = WordprocessingDocument.Open(stream, false);
        var body = doc.MainDocumentPart?.Document?.Body;
        if (body is null) return string.Empty;
        return string.Join("\n", body.Descendants<Paragraph>().Select(p => p.InnerText)).Trim();
    }
}
