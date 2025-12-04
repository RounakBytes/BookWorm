using AutoMapper;
using BookWorm.Controllers.Resources;
using BookWorm.Core.Models;
using BookWorm.Core;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;

namespace BookWorm.Controllers
{

    [Route("api/[controller]")]
    public class BooksController : Controller
    {
        private readonly IMapper mapper;
        private readonly IBookRepository repository;
        private readonly IUnitOfWork unitOfWork;

        public BooksController(
            IMapper mapper, 
            IBookRepository repository,
            IUnitOfWork unitOfWork)
        {
            this.mapper = mapper;
            this.repository = repository;
            this.unitOfWork = unitOfWork;
        }

        [HttpGet]
        public async Task<IEnumerable<BookResource>> GetBooks()
        {
            var books = await repository.GetAllBooks();

            return mapper.Map<List<Book>, List<BookResource>>(books);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetBook(int id)
        {
            var book = await repository.GetBookById(id);

            if (book == null)
                return NotFound();

            var bookResource = mapper.Map<Book, BookResource>(book);

            return Ok(bookResource);
        }

        [HttpGet("category/{category}")]
        public async Task<IEnumerable<BookResource>> GetBooksByCategory(string category)
        {
            var books = await repository.GetBooksByCategory(category);

            return mapper.Map<List<Book>, List<BookResource>>(books);
        }

        [HttpPost]
        public async Task<IActionResult> CreateBook([FromBody] BookResource bookResource)
        {
            var book = mapper.Map<BookResource, Book>(bookResource);

            repository.AddBook(book);
            await unitOfWork.CompleteAsync();

            book = await repository.GetBookById(book.Id);

            var result = mapper.Map<Book, BookResource>(book);

            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBook(int id, [FromBody] BookResource bookResource)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var book = await repository.GetBookById(id);

            if (book == null)
                return NotFound();

            mapper.Map(bookResource, book);
            await unitOfWork.CompleteAsync();

            return Ok(mapper.Map<Book, BookResource>(book));
        }

        [HttpGet("search")]
        public async Task<IActionResult> SearchBooksGet(
            [FromQuery] string searchTerm = null,
            [FromQuery] decimal? minPrice = null,
            [FromQuery] decimal? maxPrice = null,
            [FromQuery] int? categoryId = null,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string sortBy = "title",
            [FromQuery] bool sortDescending = false)
        {
            var searchQuery = new BookSearchQueryResource
            {
                SearchTerm = searchTerm,
                MinPrice = minPrice,
                MaxPrice = maxPrice,
                CategoryId = categoryId,
                PageNumber = pageNumber,
                PageSize = pageSize,
                SortBy = sortBy,
                SortDescending = sortDescending
            };

            return await SearchBooksInternal(searchQuery);
        }

        [HttpPost("search")]
        public async Task<IActionResult> SearchBooks([FromBody] BookSearchQueryResource searchQuery)
        {
            return await SearchBooksInternal(searchQuery);
        }

        private async Task<IActionResult> SearchBooksInternal(BookSearchQueryResource searchQuery)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (searchQuery.MinPrice.HasValue && searchQuery.MaxPrice.HasValue &&
                searchQuery.MinPrice > searchQuery.MaxPrice)
            {
                ModelState.AddModelError("PriceRange", "Minimum price cannot be greater than maximum price");
                return BadRequest(ModelState);
            }

            if (!string.IsNullOrEmpty(searchQuery.SearchTerm))
            {
                searchQuery.SearchTerm = searchQuery.SearchTerm.Trim().ToLower();
                if (searchQuery.SearchTerm.Length < 3)
                {
                    return BadRequest("Search term must be at least 3 characters long");
                }
            }

            try
            {
                var (books, totalCount) = await repository.SearchBooksAsync(
                    searchQuery.SearchTerm,
                    searchQuery.MinPrice,
                    searchQuery.MaxPrice,
                    searchQuery.CategoryId,
                    searchQuery.PageNumber,
                    searchQuery.PageSize,
                    searchQuery.SortBy,
                    searchQuery.SortDescending);

                var bookResources = mapper.Map<List<Book>, List<BookResource>>(books);
                
                var totalPages = (int)Math.Ceiling((double)totalCount / searchQuery.PageSize);
                
                var result = new BookSearchResultResource
                {
                    Books = bookResources,
                    TotalCount = totalCount,
                    PageNumber = searchQuery.PageNumber,
                    PageSize = searchQuery.PageSize,
                    TotalPages = totalPages,
                    HasNextPage = searchQuery.PageNumber < totalPages,
                    HasPreviousPage = searchQuery.PageNumber > 1
                };

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An unexpected error occurred during book search operation", details = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            var book = await repository.GetBookById(id);

            if (book == null)
                return NotFound();

            repository.RemoveBook(book);
            await unitOfWork.CompleteAsync();

            return Ok();
        }
    }
}

