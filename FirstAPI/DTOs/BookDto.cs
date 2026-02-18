namespace FirstAPI.DTOs
{
    public record CreateBookDto(string Title, string Author, int YearPublished);

    public record UpdateBookDto(string Title, string Author, int? YearPublished);
}
