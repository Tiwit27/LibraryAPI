using System;
using System.Threading.Tasks;
using LibraryAPI.Dto.Request;
using LibraryAPI.Service;
using Microsoft.AspNetCore.Mvc;

namespace LibraryAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthorController: ControllerBase
{
    private readonly AuthorService _service;
    public AuthorController(AuthorService authorService)
    {
        _service = authorService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAuthors()
    {
        return Ok(await _service.GetAuthors());
    }
    
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetAuthor(int id)
    {
        var author = await _service.GetAuthor(id);
        if (author == null)
        {
            return NotFound();
        }
        return Ok(author);
    }

    [HttpPost]
    public async Task<IActionResult> CreateAuthor(CreateAuthorRequest request)
    {
        var author = await _service.CreateAuthor(request);
        return CreatedAtAction(nameof(GetAuthor), new {id = author.AuthorId}, author); 
    }

    [HttpDelete]
    public async Task<IActionResult> DeleteAuthor(int id)
    {
        var author = await _service.DeleteAuthor(id);
        if (author == null) return NotFound();
        return Ok(author);
    }
}