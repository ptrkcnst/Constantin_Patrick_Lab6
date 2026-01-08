using constantin_patrick_Lab6.Models;

namespace constantin_patrick_Lab6.ViewModels;

public class BookData
{
    public IEnumerable<Book> Books { get; set; } = Enumerable.Empty<Book>();
    public IEnumerable<Category>? Categories { get; set; }
}
