using System.ComponentModel.DataAnnotations;

namespace BookWorm.Controllers.Resources
{
    public class BookSearchQueryResource
    {
        [StringLength(100, ErrorMessage = "Search term cannot exceed 100 characters")]
        public string SearchTerm { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Minimum price must be non-negative")]
        public decimal? MinPrice { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Maximum price must be non-negative")]
        public decimal? MaxPrice { get; set; }

        public int? CategoryId { get; set; }

        [Range(1, 100, ErrorMessage = "Page size must be between 1 and 100")]
        public int PageSize { get; set; } = 10;

        [Range(1, int.MaxValue, ErrorMessage = "Page number must be positive")]
        public int PageNumber { get; set; } = 1;

        public string SortBy { get; set; } = "title";

        public bool SortDescending { get; set; } = false;
    }
}