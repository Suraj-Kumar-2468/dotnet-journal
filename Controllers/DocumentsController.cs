using DocAssistant.Api.Data;
using DocAssistant.Api.Models;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using DocAssistant.Api.Services;
using System.Text.Json;

namespace DocAssistant.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DocumentsController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IDocumentService _documentService;

    private readonly IHttpClientFactory _httpFactory;            

    private readonly IAiService _aiService; 

    public DocumentsController(AppDbContext context, IDocumentService documentService, IHttpClientFactory httpFactory, IAiService aiService)
    {
        _context = context;
        _documentService = documentService;
         _httpFactory = httpFactory;  
         _aiService = aiService;        
        
    }

    [HttpGet()]
    public async Task<ActionResult<List<Document>>> GetAll([FromQuery(Name = "search")] string? search)
    {
        
        return await _documentService.GetAllAsync(search);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Document>> GetById(int id)
    {
        var doc = await _documentService.GetByIdAsync(id);
        return doc is null ? NotFound() : doc;

    }

    [HttpPost("bulk")]
    public async Task<ActionResult<List<Document>>> CreateBulk(List<CreateDocumentRequest> requests)
    {   
        if (requests.Count == 0)    
            return BadRequest("No documents to create");
       
        List<Document> createdDocs = await _documentService.CreateBulkAsync(requests);
        return StatusCode(201, createdDocs);
    }

    [HttpPost("similarity-test")]
    public async Task<IActionResult> SimilarityTest(string textA, string textB)
    {
        var a = await _aiService.EmbedAsync(textA);
        var b = await _aiService.EmbedAsync(textB);
        return Ok(new { score = VectorMath.CosineSimilarity(a, b) });
    }

    [HttpPost("embed-test")]
    public async Task<IActionResult> EmbedTest([FromBody] string text)
    {
        var vector = await _aiService.EmbedAsync(text);
        return Ok(new { length = vector.Length, first5 = vector.Take(5) });
    }

    [HttpPost]
    public async Task<ActionResult<Document>> Create(CreateDocumentRequest request)
    {
        Document createdDocument = await _documentService.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = createdDocument.Id }, createdDocument);
    }

    [HttpPatch("{id}")]
    public async Task<ActionResult<Document>> Update(int id, UpdateDocumentRequest request)
    {   
        if (request.Title is null && request.Content is null)
            return BadRequest("Nothing to update");
        Document updatedDocument = await _documentService.UpdateAsync(id, request);
        return updatedDocument is null ? NotFound("Not found") : updatedDocument;
    } 

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        bool deleted = await _documentService.DeleteAsync(id);
        return deleted ? NoContent() : NotFound();
    }

    [HttpPost("{id}/summarize")]
    public async Task<IActionResult> Summarize(int id)
    {
        var doc = await _documentService.GetByIdAsync(id);
        if(doc == null)
        {
            return NotFound();
        }
        var summarycontent = await _aiService.SummarizeAsync(doc.Content);
        return Ok(new { id, summary = summarycontent });
    }
}