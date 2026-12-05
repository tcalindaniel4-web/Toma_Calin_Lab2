using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Toma_Calin_Lab2.Models;

namespace Toma_Calin_Lab2.Pages_BookPages
{
    public class IndexModel : PageModel
    {
        private readonly Toma_Calin_Lab2.Data.Toma_Calin_Lab2Context _context;

        public IndexModel(Toma_Calin_Lab2.Data.Toma_Calin_Lab2Context context)
        {
            _context = context;
        }

        public IList<Book> Book { get; set; } = default!;

        public async Task OnGetAsync()
        {
            Book = await _context.Book
                .Include(b => b.Author)
                .Include(b => b.Publisher)
                .ToListAsync();
        }
    }
}
