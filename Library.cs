public class Library : ILibrary
{
    List<Book> books = new List<Book>();

    public void AddBook(Book book)
    {
        books.Add(book);
    }

    public void DeleteBook(Book book)
    {
        books.Remove(book);
    }

    public void DisplayBooks()
    {
        foreach (var item in books)
        {
            Console.Write($"{item.Id }. {item.Title} {item.Author}");
            System.Console.WriteLine();
        }
    }

    public Book SearchByAuthor(string author)
    {
        foreach (var item in books)
        {
            if (item.Author == author)
            {
                return item;
            }
        }

        return null;
    }

    public Book SearchByTitle(string title)
    {
        foreach (var item in books)
        {
            if (item.Title == title)
            {
                return item;
            }
        }

        return null;
    }

    public void UpdateBook(int id)
    {
        foreach (var item in books)
        {
            if (item.Id == id)
            {
                Console.Write("Enter title of book: ");
                string? title = Console.ReadLine();

                Console.Write("Enter author of book: ");
                string?  author = Console.ReadLine() ;

                item.Title = title;
                item.Author = author;
            }
        }
    }
}