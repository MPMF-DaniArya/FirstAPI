using FirstAPI.DTOs;
using FirstAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace FirstAPI.Services
{
    public interface IBookService
    {
        Task<List<Book>> GetAllBooks();

        Task<Book?> GetBookById(int id);

        Task<Book> CreateBook(Book book);

        Task<bool> DeleteBookById(int id);

        Task<Book?> UpdateBookById(int id, UpdateBookDto request);
    }
}
