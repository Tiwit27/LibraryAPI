using System.Collections.Generic;
using System.Threading.Tasks;
using LibraryAPI.Data;
using LibraryAPI.Models;

namespace LibraryAPI.Service;

public class BookService
{
    private AppDbContext _context;
    public BookService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Book>> GetBooks()
    {
        
    }
}