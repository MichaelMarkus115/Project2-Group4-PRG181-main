using LibrarySystem.Models;

namespace LibrarySystem.Services
{
    /// <summary>
    /// Manages the collection of books and exposes library operations.
    /// </summary>
    public class LibraryService
    {
        // ─── Internal State ───────────────────────────────────────
        private readonly List<Book> _books = new();
        private int _nextId = 1;

        // ─── Constructor: Seed Demo Data ──────────────────────────
        public LibraryService()
        {
            SeedDemoData();
        }

        private void SeedDemoData()
        {
            AddBook("The Great Gatsby", "F. Scott Fitzgerald");
            AddBook("To Kill a Mockingbird", "Harper Lee");
            AddBook("1984", "George Orwell");
            AddBook("Pride and Prejudice", "Jane Austen");
            AddBook("The Catcher in the Rye", "J.D. Salinger");
        }

        // ─── 1. Add Book ──────────────────────────────────────────

        /// <summary>
        /// Adds a new book to the library and returns the assigned ID.
        /// </summary>
        public int AddBook(string title, string author)
        {
            var book = new Book(_nextId++, title, author);
            _books.Add(book);
            return book.BookId;
        }

        // ─── 2. Search Books ──────────────────────────────────────

        /// <summary>
        /// Returns all books whose title or author contains the query.
        /// </summary>
        public IReadOnlyList<Book> Search(string query)
        {
            return _books
                .Where(b => b.MatchesQuery(query))
                .ToList()
                .AsReadOnly();
        }

        // ─── 3. Borrow Book ───────────────────────────────────────

        /// <summary>
        /// Borrows a book by ID.
        /// Returns (success, message).
        /// </summary>
        public (bool Success, string Message) BorrowBook(int bookId)
        {
            var book = FindById(bookId);

            if (book is null)
                return (false, $"No book found with ID {bookId}.");

            bool borrowed = book.Borrow();

            return borrowed
                ? (true, $"✔  You have borrowed \"{book.Title}\" successfully.")
                : (false, $"✘  \"{book.Title}\" is currently Borrowed. "
                         + "Please wait until it is returned.");
        }

        // ─── 4. Return Book ───────────────────────────────────────

        /// <summary>
        /// Returns a borrowed book by ID.
        /// Returns (success, message).
        /// </summary>
        public (bool Success, string Message) ReturnBook(int bookId)
        {
            var book = FindById(bookId);

            if (book is null)
                return (false, $"No book found with ID {bookId}.");

            bool returned = book.Return();

            return returned
                ? (true, $"✔  \"{book.Title}\" has been returned. Thank you!")
                : (false, $"✘  \"{book.Title}\" is already Available — it was not borrowed.");
        }

        // ─── 5. Display Available Books ───────────────────────────

        /// <summary>
        /// Returns all books with status "Available".
        /// </summary>
        public IReadOnlyList<Book> GetAvailableBooks()
        {
            return _books
                .Where(b => b.Status == Book.StatusAvailable)
                .ToList()
                .AsReadOnly();
        }

        /// <summary>
        /// Returns every book in the library regardless of status.
        /// </summary>
        public IReadOnlyList<Book> GetAllBooks()
        {
            return _books.AsReadOnly();
        }

        // ─── Helper ───────────────────────────────────────────────
        private Book? FindById(int id) =>
            _books.FirstOrDefault(b => b.BookId == id);
    }
}
