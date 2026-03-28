namespace LibrarySystem.Models
{
    /// <summary>
    /// Represents a single book entity in the library.
    /// </summary>
    public class Book
    {
        // ─── Properties ───────────────────────────────────────────
        public int BookId { get; private set; }
        public string Title { get; private set; }
        public string Author { get; private set; }
        public string Status { get; private set; }   // "Available" | "Borrowed"

        // ─── Constants ────────────────────────────────────────────
        public const string StatusAvailable = "Available";
        public const string StatusBorrowed = "Borrowed";

        // ─── Constructor ──────────────────────────────────────────
        public Book(int bookId, string title, string author)
        {
            BookId = bookId;
            Title = title;
            Author = author;
            Status = StatusAvailable;           // Every new book starts as Available
        }

        // ─── Methods ──────────────────────────────────────────────

        /// <summary>
        /// Attempts to borrow the book.
        /// Returns true if successful, false if already borrowed.
        /// </summary>
        public bool Borrow()
        {
            if (Status == StatusBorrowed)
                return false;

            Status = StatusBorrowed;
            return true;
        }

        /// <summary>
        /// Attempts to return the book.
        /// Returns true if successful, false if it wasn't borrowed.
        /// </summary>
        public bool Return()
        {
            if (Status == StatusAvailable)
                return false;

            Status = StatusAvailable;
            return true;
        }

        /// <summary>
        /// Checks if the book matches a search query against title or author.
        /// </summary>
        public bool MatchesQuery(string query)
        {
            return Title.Contains(query, StringComparison.OrdinalIgnoreCase)
                || Author.Contains(query, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Returns a formatted single-line summary of the book.
        /// </summary>
        public override string ToString()
        {
            return $"[ID: {BookId,3}]  {Title,-30}  by {Author,-25}  [{Status}]";
        }
    }
}
