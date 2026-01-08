using constantin_patrick_Lab6.Models;

namespace constantin_patrick_Lab6.ViewModels;

public class PublisherIndexData
{
    public IEnumerable<Publisher> Publishers { get; set; } = Enumerable.Empty<Publisher>();
    public IEnumerable<Book>? Books { get; set; }
}
