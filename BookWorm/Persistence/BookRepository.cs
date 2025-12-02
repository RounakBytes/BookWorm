using BookWorm.Core;
using BookWorm.Core.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BookWorm.Persistence
{
    public class BookRepository : IBookRepository
    {
        private readonly BookWormDbContext context;

        public BookRepository(BookWormDbContext context)
        {
            this.context = context;
        }

        public async Task<List<Book>> GetAllBooks()
        {
            return await context.Books
                .ToListAsync();
        }

        public async Task<Book> GetBookById(int id)
        {
            return await context.Books
                .SingleOrDefaultAsync(b => b.Id == id);
        }

        public async Task<List<Book>> GetBooksByCategory(string category)
        {
            return await context.Books
                .Where(b => b.Category.ValueName == category)
                .ToListAsync();
        }

        public void AddBook(Book book)
        {
            context.Books
                .Add(book);
        }

        public async Task<(List<Book> books, int totalCount)> SearchBooksAsync(
            string searchTerm = null,
            decimal? minPrice = null,
            decimal? maxPrice = null,
            int? categoryId = null,
            int pageNumber = 1,
            int pageSize = 10,
            string sortBy = "title",
            bool sortDescending = false)
        {
            var query = context.Books.Include(b => b.Category).AsQueryable();

            // Apply search term filter
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(b => b.Title.Contains(searchTerm));
            }

            // Apply price range filters
            if (minPrice.HasValue)
            {
                query = query.Where(b => b.Price >= minPrice.Value);
            }

            if (maxPrice.HasValue)
            {
                query = query.Where(b => b.Price <= maxPrice.Value);
            }

            // Apply category filter
            if (categoryId.HasValue)
            {
                query = query.Where(b => b.CategoryId == categoryId.Value);
            }

            // Get total count before pagination
            var totalCount = await query.CountAsync();

            // Apply sorting
            switch (sortBy?.ToLower())
            {
                case "price":
                    query = sortDescending ? query.OrderByDescending(b => b.Price) : query.OrderBy(b => b.Price);
                    break;
                case "category":
                    query = sortDescending ? query.OrderByDescending(b => b.Category.ValueName) : query.OrderBy(b => b.Category.ValueName);
                    break;
                default:
                    query = sortDescending ? query.OrderByDescending(b => b.Title) : query.OrderBy(b => b.Title);
                    break;
            }

            // Apply pagination
            var books = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (books, totalCount);
        }

        public void RemoveBook(Book book)
        {
            context.Books
                .Remove(book);
        }
    }
}
