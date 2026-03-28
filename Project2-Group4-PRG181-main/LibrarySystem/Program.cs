using LibrarySystem.Helpers;
using LibrarySystem.Models;
using LibrarySystem.Services;

// ═══════════════════════════════════════════════════════════════
//   LIBRARY BOOK MANAGEMENT SYSTEM  —  Entry Point
// ═══════════════════════════════════════════════════════════════

var library = new LibraryService();

// ─── Banner ───────────────────────────────────────────────────
PrintBanner();

// ─── Main Loop ────────────────────────────────────────────────
bool running = true;

while (running)
{
    PrintMenu();
    int choice = ConsoleHelper.ReadMenuChoice(max: 7);

    Console.WriteLine();

    switch (choice)
    {
        case 1: HandleAddBook(); break;
        case 2: HandleSearch(); break;
        case 3: HandleBorrow(); break;
        case 4: HandleReturn(); break;
        case 5: HandleDisplayAvailable(); break;
        case 6: HandleDisplayAll(); break;
        case 7: running = false; break;
    }

    if (running)
        ConsoleHelper.PauseForUser();
}

PrintGoodbye();


// ════════════════════════════════════════════════════════════════
//   HANDLER METHODS
// ════════════════════════════════════════════════════════════════

// ─── 1. Add Book ─────────────────────────────────────────────
void HandleAddBook()
{
    ConsoleHelper.PrintInfo("  ╔══ ADD A NEW BOOK ══════════════════════════════╗");

    string title = ConsoleHelper.ReadString("  Enter Book Title  : ");
    string author = ConsoleHelper.ReadString("  Enter Book Author : ");

    int id = library.AddBook(title, author);

    ConsoleHelper.PrintSuccess($"Book added successfully! Assigned ID: {id}");
    ConsoleHelper.PrintDivider();
}

// ─── 2. Search Books ─────────────────────────────────────────
void HandleSearch()
{
    ConsoleHelper.PrintInfo("  ╔══ SEARCH BOOKS ════════════════════════════════╗");

    string query = ConsoleHelper.ReadString("  Enter title or author to search: ");
    var results = library.Search(query);

    Console.WriteLine();
    ConsoleHelper.PrintDivider();
    Console.WriteLine($"  {"ID",-5} {"Title",-30} {"Author",-25} {"Status"}");
    ConsoleHelper.PrintDivider();

    if (results.Count == 0)
    {
        ConsoleHelper.PrintWarning($"No books found matching \"{query}\".");
    }
    else
    {
        foreach (var book in results)
            PrintBookRow(book);

        Console.WriteLine();
        ConsoleHelper.PrintInfo($"  {results.Count} result(s) found.");
    }

    ConsoleHelper.PrintDivider();
}

// ─── 3. Borrow Book ──────────────────────────────────────────
void HandleBorrow()
{
    ConsoleHelper.PrintInfo("  ╔══ BORROW A BOOK ═══════════════════════════════╗");

    // Show available books first so user can pick an ID
    var available = library.GetAvailableBooks();

    if (available.Count == 0)
    {
        ConsoleHelper.PrintWarning("No books are currently available to borrow.");
        return;
    }

    PrintBookTable(available, "Available Books");

    int id = ConsoleHelper.ReadPositiveInt("\n  Enter the ID of the book to borrow: ");
    var (success, message) = library.BorrowBook(id);

    if (success) ConsoleHelper.PrintSuccess(message);
    else ConsoleHelper.PrintError(message);
}

// ─── 4. Return Book ──────────────────────────────────────────
void HandleReturn()
{
    ConsoleHelper.PrintInfo("  ╔══ RETURN A BOOK ═══════════════════════════════╗");

    // Show borrowed books so user can pick an ID
    var allBooks = library.GetAllBooks()
                          .Where(b => b.Status == Book.StatusBorrowed)
                          .ToList();

    if (allBooks.Count == 0)
    {
        ConsoleHelper.PrintWarning("No books are currently borrowed.");
        return;
    }

    PrintBookTable(allBooks, "Currently Borrowed Books");

    int id = ConsoleHelper.ReadPositiveInt("\n  Enter the ID of the book to return: ");
    var (success, message) = library.ReturnBook(id);

    if (success) ConsoleHelper.PrintSuccess(message);
    else ConsoleHelper.PrintError(message);
}

// ─── 5. Display Available Books ──────────────────────────────
void HandleDisplayAvailable()
{
    var books = library.GetAvailableBooks();
    PrintBookTable(books, "All Available Books");
}

// ─── 6. Display All Books ────────────────────────────────────
void HandleDisplayAll()
{
    var books = library.GetAllBooks();
    PrintBookTable(books, "Complete Library Catalogue");
}


// ════════════════════════════════════════════════════════════════
//   DISPLAY HELPERS
// ════════════════════════════════════════════════════════════════

void PrintBookTable(IEnumerable<Book> books, string heading)
{
    Console.WriteLine();
    ConsoleHelper.PrintInfo($"  📚  {heading.ToUpper()}");
    ConsoleHelper.PrintDivider('═');
    Console.WriteLine($"  {"ID",-5} {"Title",-30} {"Author",-25} {"Status"}");
    ConsoleHelper.PrintDivider();

    int count = 0;
    foreach (var book in books)
    {
        PrintBookRow(book);
        count++;
    }

    if (count == 0)
        ConsoleHelper.PrintWarning("  No records to display.");

    ConsoleHelper.PrintDivider('═');
    ConsoleHelper.PrintInfo($"  Total: {count} book(s).");
}

void PrintBookRow(Book book)
{
    // Colour-code by status
    if (book.Status == Book.StatusBorrowed)
        Console.ForegroundColor = ConsoleColor.DarkYellow;
    else
        Console.ForegroundColor = ConsoleColor.White;

    Console.WriteLine($"  {book.BookId,-5} {book.Title,-30} {book.Author,-25} {book.Status}");
    Console.ResetColor();
}

void PrintMenu()
{
    Console.WriteLine();
    ConsoleHelper.PrintDivider('═');
    ConsoleHelper.PrintInfo("  📖  MAIN MENU");
    ConsoleHelper.PrintDivider();
    Console.WriteLine("   1.  Add a Book");
    Console.WriteLine("   2.  Search for a Book");
    Console.WriteLine("   3.  Borrow a Book");
    Console.WriteLine("   4.  Return a Book");
    Console.WriteLine("   5.  Display Available Books");
    Console.WriteLine("   6.  Display All Books");
    ConsoleHelper.PrintDivider();
    Console.WriteLine("   7.  Exit");
    ConsoleHelper.PrintDivider('═');
}

void PrintBanner()
{
    Console.Clear();
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine(@"
  ╔══════════════════════════════════════════════════════════╗
  ║                                                          ║
  ║        📚  LIBRARY BOOK MANAGEMENT SYSTEM  📚            ║
  ║                                                          ║
  ╚══════════════════════════════════════════════════════════╝");
    Console.ResetColor();
    Console.WriteLine("  5 demo books have been loaded into the system.\n");
}

void PrintGoodbye()
{
    Console.WriteLine();
    ConsoleHelper.PrintDivider('═');
    ConsoleHelper.PrintInfo("  Thank you for using the Library System. Goodbye! 👋");
    ConsoleHelper.PrintDivider('═');
    Console.WriteLine();
}
