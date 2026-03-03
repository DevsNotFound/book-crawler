using BookCrawler.Domain.Entites;
using Microsoft.AspNetCore.Mvc;

namespace BookCrawler.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class ProductController : ControllerBase
{
    
    [HttpGet("/{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        return Ok(new { Id = id, Name = "Livro Exemplo" });
    }
    
    [HttpGet]
    public async Task<ActionResult> Search([FromQuery] string query)
    {
        if (string.IsNullOrEmpty(query))
            return Ok(new List<Object>());
        
        return Ok(new List<Object>{new {Name = $"Resultado para: {query}"}});
    }
}