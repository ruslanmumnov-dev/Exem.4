public class Library : Ilibrary 
{
     
    public void AddBook(Book book)
    {
        books.Add(book);
    }

    public void Deletebook(Book book)
    {
         books.Remove(book);
    }

    public void Displaybooks()
    {
       List<Book> books= new List<Book>();
       foreach (var item in books)
       {
        Console.WriteLine(item);
       }
    }
     public Book SearchByAuthor(string Author)
    {
        foreach (var item in books)
        {
            if (item.Author == Author)
            {
                return item;
            }
        }
        return null;
    }
    

    public Book? SearchByTitle(string title)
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

    public void Updatebook(int Id)
    {
       foreach (var item in books)
       {
            if (item.Id == Id)
            {
                System.Console.Write($"Enter title of book:");
                string? title =Console.ReadLine();
                 System.Console.Write($"Enter Author of book:");
                string? author =Console.ReadLine();

                item.Title = title;
                item.Author = author;

            }
       }
    }
}
