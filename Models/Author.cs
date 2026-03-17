using System.Collections.Generic;

namespace LibraryAPI.Models;

public class Author
{
    public int AuthorId { get; set; }
    public required string Name { get; set; }
    public List<Book> Books { get; set; } = new();
}