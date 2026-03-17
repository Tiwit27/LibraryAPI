using System.Collections.Generic;
using System.Threading.Tasks;
using LibraryAPI.Data;
using LibraryAPI.Dto.Request;
using LibraryAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryAPI.Service;

public class AuthorService
{
    private AppDbContext _context;
    public AuthorService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Author>> GetAuthors()
    {
        return await _context.Authors.ToListAsync();
    }
    
    public async Task<Author?> GetAuthor(int id) 
    {
        return await _context.Authors.FindAsync(id);
    }

    public async Task<Author> CreateAuthor(CreateAuthorRequest request)
    {
        var author = new Author { Name = request.Name };
        await _context.Authors.AddAsync(author);
        await _context.SaveChangesAsync();
        return author;
    }

    public async Task<Author?> DeleteAuthor(int id)
    {
        var author = await _context.Authors.FindAsync(id);
        if (author == null) return null;
        _context.Authors.Remove(author);
        await _context.SaveChangesAsync();
        return author;
    }
}