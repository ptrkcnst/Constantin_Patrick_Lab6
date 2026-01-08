using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using constantin_patrick_Lab6.Data;
using constantin_patrick_Lab6.Models;

namespace constantin_patrick_Lab6.Pages.Borrowings;

public class IndexModel : PageModel
{
    private readonly constantin_patrick_Lab6Context _context;

    public IndexModel(constantin_patrick_Lab6Context context)
    {
        _context = context;
    }

    public IList<Borrowing> Borrowing { get; private set; } = new List<Borrowing>();

    public async Task OnGetAsync()
    {
        Borrowing = await _context.Borrowing
            .Include(b => b.Book)
            .ThenInclude(b => b.Author)
            .Include(b => b.Member)
            .AsNoTracking()
            .ToListAsync();
    }
}
