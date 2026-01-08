using System.ComponentModel.DataAnnotations;

namespace constantin_patrick_Lab6.Models;

public class Author
{
    public int ID { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;

    [Display(Name = "Full Name")]
    public string FullName => FirstName + " " + LastName;

    public ICollection<Book>? Books { get; set; }
}
