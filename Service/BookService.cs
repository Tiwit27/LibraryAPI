using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LibraryAPI.Data;
using LibraryAPI.Dto.Request;
using LibraryAPI.Dto.Response;
using LibraryAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryAPI.Service;

public class BookService
{
    private AppDbContext _context;
    public BookService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<BookResponse>> GetBooks()
    {
        return await _context.Books
            .Include(b => b.Author)
            .Select(b => new BookResponse
            {
                BookId = b.BookId,
                Title = b.Title,
                Year = b.Year,
                AuthorId = b.AuthorId,
                AuthorName = b.Author.Name
            }).ToListAsync();
    }

    public async Task<BookResponse?> GetBook(int id)
    {
        return await _context.Books
            .Where(b => b.BookId == id)
            .Include(b => b.Author)
            .Select(b => new BookResponse
            {
                BookId = b.BookId,
                Title = b.Title,
                Year = b.Year,
                AuthorId = b.AuthorId,
                AuthorName = b.Author.Name
            }).FirstOrDefaultAsync();
    }

    public async Task<BookResponse> CreateBook(CreateBookRequest request)
    {
        var book = new Book
        {
            AuthorId = request.AuthorId,
            Title = request.Title,
            Year = request.Year
        };
        await _context.Books.AddAsync(book);
        await _context.SaveChangesAsync();
        return await _context.Books
            .Include(b => b.Author)
            .Where((b => b.AuthorId == request.AuthorId))
            .Select(b => new BookResponse
            {
                BookId = b.BookId,
                Title = b.Title,
                Year = b.Year,
                AuthorId = b.AuthorId,
                AuthorName = b.Author.Name
            }).FirstAsync();
    }
}