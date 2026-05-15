namespace JobAssistantApi.Services.Interfaces;

public interface IDocumentParser
{
    string ExtractText(IFormFile file);
}
