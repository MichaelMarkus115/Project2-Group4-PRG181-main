namespace LibrarySystem.Models
{
    //<summary>
    //represents a single book within the library
    //<summary>

    public class Book
    {
        //Properties of the book class
        public int BookID { get; private set; }
        public string Title { private get; set; }
        public string Author { private get; set; }
        public int PublicationYear { private get; set; }
    }
}