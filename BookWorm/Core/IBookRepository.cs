using BookWorm.Core.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BookWorm.Core
{
    public interface IBookRepository
    {
        Task<List<Book>> GetAllBooks();

        Task<Book> GetBookById(int id);

        Task<List<Book>> GetBooksByCategory(string category);

        Task<(List<Book> books, int totalCount)> SearchBooksAsync(
            string searchTerm = null,
            decimal? minPrice = null,
            decimal? maxPrice = null,
            int? categoryId = null,
            int pageNumber = 1,
            int pageSize = 10,
            string sortBy = "title",
            bool sortDescending = false);

        void AddBook(Book book);

        void RemoveBook(Book book);
    }
}
