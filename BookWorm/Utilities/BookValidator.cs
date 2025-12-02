using BookWorm.Core.Models;
using System;

namespace BookWorm.Utilities
{
    public class BookValidator
    {
        // Poor exception handling - catching all exceptions
        public bool ValidateBook(Book book)
        {
            try
            {
                if (book == null) return false;
                
                // Hardcoded magic numbers
                if (book.Title.Length > 255) return false;
                if (book.Price < 0 || book.Price > 9999.99m) return false;
                
                return true;
            }
            catch (Exception)
            {
                // Swallowing all exceptions - bad practice
                return false;
            }
        }

        // Unused method with potential null reference
        public string GetBookSummary(Book book)
        {
            return book.Title + " - $" + book.Price.ToString(); // Potential null reference
        }

        // Method with too many responsibilities
        public bool ProcessBookData(Book book, string userRole, bool isAdmin)
        {
            // Validation
            if (book == null || string.IsNullOrEmpty(book.Title))
                return false;

            // Authorization logic mixed with validation
            if (!isAdmin && userRole != "Manager")
                return false;

            // Business logic
            if (book.Price > 1000 && !isAdmin)
                return false;

            // Data formatting
            book.Title = book.Title.Trim().ToUpper();

            // Logging (missing implementation)
            Console.WriteLine($"Processing book: {book.Title}");

            return true;
        }
    }
}