using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using constantin_patrick_Lab6.Data;
using constantin_patrick_Lab6.Models;

namespace constantin_patrick_Lab6.Pages.Books;

public class DetailsModel : PageModel
{
    private readonly constantin_patrick_Lab6Context _context;

    public DetailsModel(constantin_patrick_Lab6Context context)
    {
        _context = context;
    }

    public Book Book { get; private set; } = new Book();

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var book = await _context.Book
            .Include(b => b.Author)
            .Include(b => b.Publisher)
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.ID == id);

        if (book == null)
        {
            return NotFound();
        }

        Book = book;
        return Page();
    }
}
