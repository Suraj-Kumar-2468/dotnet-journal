using DocAssistant.Api.Models;

namespace DocAssistant.Api.Services;

public interface IDocumentService
{
    Task<List<Document>> GetAllAsync(string? search);
    Task<Document> GetByIdAsync(int id);

    Task<Document> CreateAsync(CreateDocumentRequest request);
}