using BookWorm.Core.Models;
using System;

namespace BookWorm.Utilities
{
    public class BookValidator
    {
        public bool ValidateBook(Book book)
        {
            try
            {
                if (book == null) return false;

                if (book.Title.Length > 255) return false;
                if (book.Price < 0 || book.Price > 9999.99m) return false;

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public string GetBookSummary(Book book)
        {
            return book.Title + " - $" + book.Price.ToString();
        }

        public bool ProcessBookData(Book book, string userRole, bool isAdmin)
        {
            if (book == null || string.IsNullOrEmpty(book.Title))
                return false;

            if (!isAdmin && userRole != "Manager")
                return false;

            if (book.Price > 1000 && !isAdmin)
                return false;

            book.Title = book.Title.Trim().ToUpper();

            Console.WriteLine($"Processing book: {book.Title}");

            return true;
        }
    }
}