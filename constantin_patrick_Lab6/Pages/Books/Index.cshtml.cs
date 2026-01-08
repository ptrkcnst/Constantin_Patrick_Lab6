using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using constantin_patrick_Lab6.Data;
using constantin_patrick_Lab6.Models;
using constantin_patrick_Lab6.ViewModels;

namespace constantin_patrick_Lab6.Pages.Books;

public class IndexModel : PageModel
{
    private readonly constantin_patrick_Lab6Context _context;

    public IndexModel(constantin_patrick_Lab6Context context)
    {
        _context = context;
    }

    public BookData BookD { get; private set; } = new BookData();
    public int BookID { get; set; }
    public string TitleSort { get; set; } = string.Empty;
    public string AuthorSort { get; set; } = string.Empty;

    public async Task OnGetAsync(int? id, string? sortOrder)
    {
        TitleSort = string.IsNullOrEmpty(sortOrder) ? "title_desc" : "";
        AuthorSort = sortOrder == "author" ? "author_desc" : "author";

        var books = await _context.Book
            .Include(b => b.Author)
            .Include(b => b.Publisher)
            .Include(b => b.BookCategories)
            .ThenInclude(b => b.Category)
            .AsNoTracking()
            .ToListAsync();

        IEnumerable<Book> ordered = books;

        switch (sortOrder)
        {
            case "title_desc":
                ordered = ordered.OrderByDescending(s => s.Title);
                break;
            case "author_desc":
                ordered = ordered.OrderByDescending(s => s.Author == null ? "" : s.Author.FullName);
                break;
            case "author":
                ordered = ordered.OrderBy(s => s.Author == null ? "" : s.Author.FullName);
                break;
            default:
                ordered = ordered.OrderBy(s => s.Title);
                break;
        }

        BookD = new BookData { Books = ordered };

        if (id != null)
        {
            BookID = id.Value;
            var book = BookD.Books.Where(i => i.ID == id.Value).Single();
            BookD.Categories = book.BookCategories == null ? Enumerable.Empty<Category>() : book.BookCategories.Select(s => s.Category);
        }
    }
}
