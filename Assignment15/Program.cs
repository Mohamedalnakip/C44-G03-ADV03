namespace Assignment15;

class Program
{
    static void Main(string[] args)
    {
        List<Book> books = new List<Book>
        {
            new Book("9781234567890", "C# Basics", ["Mohamed Faisal"], new DateTime(2023,5,7), 277),
            new Book("9780987654321", "Advanced C#", ["Ali Faisal", "Mohamed Faisal"], new DateTime(2020,5,9), 203)
        };

        Console.WriteLine(" Case (a): User Defined Delegate ");
        LibraryEngine.ProcessBooks(books, BookFunctions.GetTitle);
        LibraryEngine.ProcessBooks(books, BookFunctions.GetAuthors);
        LibraryEngine.ProcessBooks(books, BookFunctions.GetPrice);

        
        Console.WriteLine("\n Case (b): Built-in Delegate ");
        LibraryEngine.ProcessBooks(books, BookFunctions.GetTitle);
        LibraryEngine.ProcessBooks(books, BookFunctions.GetAuthors);
        LibraryEngine.ProcessBooks(books, BookFunctions.GetPrice);

        Console.WriteLine("\n Case (b) with Lambda ");
        LibraryEngine.ProcessBooks(books, b => $"Full Info: {b.Title}, {string.Join(", ", b.Authors)}, {b.Price:C}, {b.ISBN}");
    }
}