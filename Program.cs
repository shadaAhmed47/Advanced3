using static Advanced3.LibraryFunctions;

namespace Advanced3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Book> Books = [
                new Book("125", "Zahra", ["Omar","Walid"],152.5M),
                new Book("126", "Armada", ["Salma","Ahmed"],200.5M),
                ];

            LibraryEngineClass.ProcessBook(Books, BookFunctions.GetAuthors);
            //Book b = new Book("125", "Zahra", ["Omar", "Walid"], 152.5M);
            //LibraryEngineClass.ProcessBook(Books, BookFunctions.GetPrice);

            //Func<Book, string> func = BookFunctions.GetISBN;
            //Console.Write( func(b));

            //Func<Book, string> BookIsbn = delegate (Book b) { return b.ISBN ; };
            //Console.WriteLine(BookIsbn(b));

            //Func<Book , decimal> BookPrice= (b)=> b.Price;
            //Console.WriteLine(BookPrice(b));

        }
    }
}
