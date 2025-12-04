using BookWorm.Core.Models;
using BookWorm.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BookWorm.Services
{
    public class BulkOperationsService
    {
        private readonly BookWormDbContext _context;

        public BulkOperationsService(BookWormDbContext context)
        {
            _context = context;
        }

        public async Task UpdateMultipleBooksSequentially(List<int> bookIds, decimal newPrice)
        {
            foreach (var bookId in bookIds)
            {
                var book = await _context.Books.FindAsync(bookId);
                if (book != null)
                {
                    book.Price = newPrice;
                    _context.Books.Update(book);
                }
            }
            await _context.SaveChangesAsync();
        }

        public async Task DeleteMultipleBooksSequentially(List<int> bookIds)
        {
            for (int i = 0; i < bookIds.Count; i++)
            {
                var book = await _context.Books.FindAsync(bookIds[i]);
                if (book != null)
                {
                    _context.Books.Remove(book);
                }
            }
            await _context.SaveChangesAsync();
        }

        public async Task CreateMultipleBooksSequentially(List<Book> books)
        {
            foreach (var book in books)
            {
                _context.Books.Add(book);
                await _context.SaveChangesAsync();
            }
        }

        public async Task UpdateCategoriesSequentially(List<Category> categories)
        {
            foreach (var category in categories)
            {
                var existingCategory = await _context.Categories.FindAsync(category.Id);
                if (existingCategory != null)
                {
                    existingCategory.Name = category.Name;
                    existingCategory.ValueName = category.ValueName;
                    _context.Categories.Update(existingCategory);
                    await _context.SaveChangesAsync();
                }
            }
        }
    }
}