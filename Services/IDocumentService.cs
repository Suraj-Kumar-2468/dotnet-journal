using DocAssistant.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace DocAssistant.Api.Services;

public interface IDocumentService
{
    Task<List<Document>> GetAllAsync(string? search);
    Task<Document?> GetByIdAsync(int id);

    Task<Document> CreateAsync(CreateDocumentRequest request);

    Task<bool> DeleteAsync(int id);

    Task<Document?> UpdateAsync(int id, UpdateDocumentRequest request);

    Task<List<Document>> CreateBulkAsync(List<CreateDocumentRequest> request);
}