using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.AspNetCore.Http;
using Moq;

namespace JobAssistantApi.Tests.Helpers;

public static class FormFileHelper
{
    public static IFormFile Create(byte[] content, string fileName)
    {
        var stream = new MemoryStream(content);
        var mock = new Mock<IFormFile>();
        mock.Setup(f => f.FileName).Returns(fileName);
        mock.Setup(f => f.Length).Returns(content.Length);
        mock.Setup(f => f.OpenReadStream()).Returns(stream);
        return mock.Object;
    }

    public static IFormFile CreateDocx(string paragraphText)
    {
        using var ms = new MemoryStream();
        using (var doc = WordprocessingDocument.Create(ms, WordprocessingDocumentType.Document, true))
        {
            var main = doc.AddMainDocumentPart();
            main.Document = new Document(
                new Body(new Paragraph(new Run(new Text(paragraphText))))
            );
        }
        return Create(ms.ToArray(), "resume.docx");
    }
}
