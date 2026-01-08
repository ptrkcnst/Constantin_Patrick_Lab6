using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using constantin_patrick_Lab6.Data;
using constantin_patrick_Lab6.Models;
using constantin_patrick_Lab6.ViewModels;

namespace constantin_patrick_Lab6.Pages.Publishers;

public class IndexModel : PageModel
{
    private readonly constantin_patrick_Lab6Context _context;

    public IndexModel(constantin_patrick_Lab6Context context)
    {
        _context = context;
    }

    public IList<Publisher> Publisher { get; set; } = new List<Publisher>();
    public PublisherIndexData PublisherData { get; set; } = new PublisherIndexData();
    public int PublisherID { get; set; }

    public async Task OnGetAsync(int? id)
    {
        PublisherData = new PublisherIndexData
        {
            Publishers = await _context.Publisher
                .Include(i => i.Books)
                .ThenInclude(c => c.Author)
                .OrderBy(i => i.PublisherName)
                .AsNoTracking()
                .ToListAsync()
        };

        if (id != null)
        {
            PublisherID = id.Value;
            var publisher = PublisherData.Publishers.Where(i => i.ID == id.Value).Single();
            PublisherData.Books = publisher.Books;
        }
    }
}
