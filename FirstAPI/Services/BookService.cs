using FirstAPI.Data;
using FirstAPI.DTOs;
using FirstAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FirstAPI.Services
{
    public class BookService : IBookService
    {
        private readonly FirstAPIContext _context;

        public BookService(FirstAPIContext context)
        {
            _context = context;
        }

        public async Task<List<Book>> GetAllBooks()
        {
            return await _context.Books.ToListAsync();
        }

        public async Task<Book?> GetBookById(int id)
        {
            return await _context.Books.FindAsync(id) ;
        }

        public async Task<Book> CreateBook(Book book)
        {
            _context.Books.Add(book);
            await _context.SaveChangesAsync();
            return book;
        }

        public async Task<bool> DeleteBookById(int id)
        {
            var book = await _context.Books.FindAsync(id);

            if (book == null) return false;

            _context.Books.Remove(book);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<Book?> UpdateBookById(int id, UpdateBookDto request)
        {
            var book = await _context.Books.FindAsync(id);

            if (book == null) return null;

            book.Title = request.Title;
            book.Author = request.Author;
            book.YearPublished = request.YearPublished.Value;

            await _context.SaveChangesAsync();

            return book;
        }
    }
}
