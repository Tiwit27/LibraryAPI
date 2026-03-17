namespace LibraryAPI.Dto.Request;

public class CreateBookRequest
{
    public required string Title { get; set; }
    public int Year { get; set; }
    public int AuthorId { get; set; }
}