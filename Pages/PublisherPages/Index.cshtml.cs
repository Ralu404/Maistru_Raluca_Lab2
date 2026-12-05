using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Maistru_Raluca_Lab2.Models;

namespace Maistru_Raluca_Lab2.Pages.PublisherPages;

public class IndexModel : PageModel
{
    private readonly Maistru_Raluca_Lab2Context _context;

    public IndexModel(Maistru_Raluca_Lab2Context context)
    {
        _context = context;
    }

    public IList<Publisher> Publisher { get; set; } = default!;

    public async Task OnGetAsync()
    {
        Publisher = await _context.Publisher.ToListAsync();
    }
}
