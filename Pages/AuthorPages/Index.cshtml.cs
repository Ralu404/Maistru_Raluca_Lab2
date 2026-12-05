using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Maistru_Raluca_Lab2.Models;

namespace Maistru_Raluca_Lab2.Pages.AuthorPages;

public class IndexModel : PageModel
{
    private readonly Maistru_Raluca_Lab2Context _context;

    public IndexModel(Maistru_Raluca_Lab2Context context)
    {
        _context = context;
    }

    public IList<Author> Author { get; set; } = default!;

    public async Task OnGetAsync()
    {
        Author = await _context.Author.ToListAsync();
    }
}
