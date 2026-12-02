public interface ILibrary
{
    void AddBook(Book book);
    void DeleteBook(Book book);
    void DisplayBooks();
    Book SearchByAuthor(string author);
    Book SearchByTitle(string title);
    void UpdateBook(int id);
}