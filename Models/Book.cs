namespace LibraryAPI.Models;

public class Book
{
    public int BookId { get; set; }
    public required string Title { get; set; }
    public int Year { get; set; }
    public int AuthorId { get; set; }
    public required Author Author { get; set; }
}