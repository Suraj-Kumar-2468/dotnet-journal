using DocAssistant.Api.Data;
using DocAssistant.Api.Models;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System.Threading.Tasks;
using DocAssistant.Api.Services;
using System.Text.Json;
using Microsoft.AspNetCore.Http.HttpResults;

namespace DocAssistant.Api.Services;


public class DocumentService : IDocumentService
{
    private readonly AppDbContext _context;
    public DocumentService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Document>> GetAllAsync(string? search)
    {
        var docs = _context.Documents.AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.Trim();
            docs = docs.Where(d => EF.Functions.Like(d.Title, $"%{search}%")
                                || EF.Functions.Like(d.Content, $"%{search}%"));
        }
        return await docs.ToListAsync();
    }

    public async Task<Document> GetByIdAsync(int id)
    {
        return await _context.Documents.FindAsync(id);
    }

    public async Task<Document> CreateAsync(CreateDocumentRequest request)
    {
        var doc = new Document
        {
            Title = request.Title,
            Content = request.Content,
            CreatedAt = DateTime.UtcNow
        };
        _context.Documents.Add(doc);
        await _context.SaveChangesAsync();
        return doc;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var doc = await _context.Documents.FindAsync(id);
        if (doc is null) return false;
        _context.Documents.Remove(doc);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<List<Document>> CreateBulkAsync(List<CreateDocumentRequest> request)
    {
        var docs = new List<Document>();
        foreach (var item in request)
        {
            var doc = new Document
            {
                Title = item.Title,
                Content = item.Content,
                CreatedAt = DateTime.UtcNow
            };
            docs.Add(doc);
        }
        _context.Documents.AddRange(docs);
        await _context.SaveChangesAsync();
        return docs;
    }

    public async Task<Document> UpdateAsync(int id, UpdateDocumentRequest request)
    {

        // SERVICE mein jaayega ↓
        var doc = await _context.Documents.FindAsync(id);
        if (doc is null) return null;        // ← service mein: return null;
        doc.Title = request?.Title is null ? doc.Title : request?.Title;
        doc.Content = request?.Content is null ? doc.Content : request?.Content;
        await _context.SaveChangesAsync();
        return doc;
    }
}