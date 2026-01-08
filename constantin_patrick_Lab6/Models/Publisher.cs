namespace constantin_patrick_Lab6.Models;

public class Publisher
{
    public int ID { get; set; }
    public string PublisherName { get; set; } = string.Empty;
    public ICollection<Book>? Books { get; set; }
}
