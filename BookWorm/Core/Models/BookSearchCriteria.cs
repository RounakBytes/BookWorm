using System.ComponentModel.DataAnnotations;

namespace BookWorm.Core.Models
{
    public class BookSearchCriteria
    {
        public string SearchTerm { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public int? CategoryId { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string SortBy { get; set; } = "title";
        public bool SortDescending { get; set; } = false;

        public bool IsValid()
        {
            if (PageNumber < 1 || PageSize < 1 || PageSize > 100)
                return false;

            if (MinPrice.HasValue && MaxPrice.HasValue && MinPrice > MaxPrice)
                return false;

            if (MinPrice < 0 || MaxPrice < 0)
                return false;

            return true;
        }
    }
}