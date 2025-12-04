using BookWorm.Core;
using BookWorm.Core.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;

namespace BookWorm.Services
{
    public class BookSearchService
    {
        private readonly IBookRepository _repository;
        private readonly string _connectionString;

        public BookSearchService(IBookRepository repository, string connectionString)
        {
            _repository = repository;
            _connectionString = connectionString;
        }

        // Potential SQL Injection vulnerability - for AI reviewer to catch
        public async Task<List<Book>> SearchBooksUnsafe(string searchTerm)
        {
            var books = new List<Book>();
            
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                var query = $"SELECT * FROM Books WHERE Title LIKE '%{searchTerm}%'"; // SQL Injection risk!
                
                using (var command = new SqlCommand(query, connection))
                {
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            books.Add(new Book
                            {
                                Id = reader.GetInt32("Id"),
                                Title = reader.GetString("Title"),
                                Price = reader.GetDecimal("Price"),
                                CategoryId = reader.GetInt32("CategoryId"),
                                ImageUrl = reader.IsDBNull("ImageUrl") ? null : reader.GetString("ImageUrl")
                            });
                        }
                    }
                }
            }
            
            return books;
        }

        // Memory leak potential - missing disposal
        public async Task<List<Book>> SearchBooksWithLeak(string searchTerm)
        {
            var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();
            
            // Connection never disposed - memory leak!
            var query = "SELECT * FROM Books WHERE Title LIKE @searchTerm";
            var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@searchTerm", $"%{searchTerm}%");
            
            var books = new List<Book>();
            var reader = await command.ExecuteReaderAsync();
            
            while (await reader.ReadAsync())
            {
                books.Add(new Book
                {
                    Id = reader.GetInt32("Id"),
                    Title = reader.GetString("Title"),
                    Price = reader.GetDecimal("Price")
                });
            }
            
            return books;
        }

        // Proper implementation
        public async Task<List<Book>> SearchBooksSafe(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return new List<Book>();

            var (books, _) = await _repository.SearchBooksAsync(searchTerm: searchTerm);
            return books;
        }
    }
}