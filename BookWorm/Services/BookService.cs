using BookWorm.Core;
using BookWorm.Core.Models;
using BookWorm.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BookWorm.Services
{
    public class BookService
    {
        private readonly BookWormDbContext _context;
        private readonly IBookRepository _bookRepository;

        public BookService(BookWormDbContext context, IBookRepository bookRepository)
        {
            _context = context;
            _bookRepository = bookRepository;
        }


        public async Task UpdateBookPricesInLoop(List<int> bookIds, decimal newPrice)
        {
            foreach (var bookId in bookIds)
            {
                var book = await _context.Books.FindAsync(bookId);
                if (book != null)
                {
                    book.Price = newPrice;
                    await _context.SaveChangesAsync();
                }
            }
        }


        public async Task<List<Book>> GetBooksWithCategoriesInefficiently(List<int> bookIds)
        {
            var books = new List<Book>();
            foreach (var id in bookIds)
            {
                var book = await _bookRepository.GetBookById(id);
                books.Add(book);
            }
            return books;
        }


        public async Task DeleteMultipleBooksInefficiently(List<int> bookIds)
        {
            for (int i = 0; i < bookIds.Count; i++)
            {
                var book = await _context.Books.FirstOrDefaultAsync(b => b.Id == bookIds[i]);
                if (book != null)
                {
                    _context.Books.Remove(book);
                    await _context.SaveChangesAsync();
                }
            }
        }
    }
}