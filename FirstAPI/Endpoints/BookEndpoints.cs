using FirstAPI.DTOs;
using FirstAPI.Models;
using FirstAPI.Services;

namespace FirstAPI.Endpoints
{
    public static class BookEndpoints
    {
        public static void MapBookEndpoints(this IEndpointRouteBuilder routes)
        {
            var group = routes.MapGroup("/books");

            group.MapGet("/", async (IBookService service) =>
            {
                var books = await service.GetAllBooks();
                return Results.Ok(books);
            });

            group.MapGet("/{id}", async (IBookService service, int id) =>
            {
                var book = await service.GetBookById(id);

                return book is not null ? Results.Ok(book) : 
                Results.NotFound(new { Message = $"Buku dengan ID {id} tidak ditemukan" });
            });

            group.MapPost("/", async (IBookService service, CreateBookDto request) =>
            {
                if (string.IsNullOrWhiteSpace(request.Title))
                {
                    return Results.BadRequest("Nama buku tidak boleh kosong");
                }

                if (string.IsNullOrWhiteSpace(request.Author))
                {
                    return Results.BadRequest("Nama author tidak boleh kosong");
                }

                if (request.YearPublished < 0)
                {
                    return Results.BadRequest("Tahun rilis tidak valid");
                }

                var newBook = new Book
                {
                    Title = request.Title,
                    Author = request.Author,
                    YearPublished = request.YearPublished,
                };

                await service.CreateBook(newBook);
                
                return Results.Ok(newBook);
            });

            group.MapDelete("/{id}", async (IBookService service, int id) =>
            {
                var isDeleted = await service.DeleteBookById(id);

                if (!isDeleted)
                {
                    return Results.NotFound(new
                    {
                        Message = $"Gagal menghapus. Buku dengan ID {id} tidak ditemukan."
                    });
                }

                return Results.NoContent();
            });

            group.MapPut("/{id}", async (IBookService service, int id, UpdateBookDto request) =>
            {
                if (string.IsNullOrWhiteSpace(request.Title))
                {
                    return Results.BadRequest("Title book tidak boleh kosong");
                }

				if (string.IsNullOrWhiteSpace(request.Author))
                {
					return Results.BadRequest("Author tidak boleh kosong");
                }

				if (request.YearPublished == null || request.YearPublished < 0)
                {
					return Results.BadRequest("Tahun rilis harus diisi dan valid");
                }

                var updatedBook = await service.UpdateBookById(id, request);

                if (updatedBook == null)
                {
                    return Results.NotFound(new { Message = $"Gagal Update. Book dengan id {id} tidak ditemukan" });
                }

                return Results.Ok(updatedBook);
			});
        }
    }
}
