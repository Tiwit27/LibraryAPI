namespace LibraryAPI.Dto.Response;

public class BookResponse
{
    public int BookId { get; set; }
    public required string Title { get; set; }
    public int Year { get; set; }
    public int AuthorId { get; set; }
    public required string AuthorName { get; set; }
}