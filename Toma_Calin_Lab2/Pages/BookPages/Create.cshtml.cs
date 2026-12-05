using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Toma_Calin_Lab2.Models;

namespace Toma_Calin_Lab2.Pages_BookPages
{
    public class CreateModel : PageModel
    {
        private readonly Toma_Calin_Lab2.Data.Toma_Calin_Lab2Context _context;

        public CreateModel(Toma_Calin_Lab2.Data.Toma_Calin_Lab2Context context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            PopulateDropDowns();
            return Page();
        }

        [BindProperty]
        public Book Book { get; set; } = default!;

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                PopulateDropDowns();
                return Page();
            }

            _context.Book.Add(Book);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }

        private void PopulateDropDowns()
        {
            var authorList = _context.Author.Select(x => new
            {
                x.ID,
                FullName = x.LastName + " " + x.FirstName
            });
            ViewData["AuthorID"] = new SelectList(authorList, "ID", "FullName");
            ViewData["PublisherID"] = new SelectList(_context.Set<Publisher>(), "ID", "PublisherName");
        }
    }
}
