using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Toma_Calin_Lab2.Data;
using Toma_Calin_Lab2.Models;

namespace Toma_Calin_Lab2.Pages_AuthorPages
{
    public class IndexModel : PageModel
    {
        private readonly Toma_Calin_Lab2.Data.Toma_Calin_Lab2Context _context;

        public IndexModel(Toma_Calin_Lab2.Data.Toma_Calin_Lab2Context context)
        {
            _context = context;
        }

        public IList<Author> Author { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Author = await _context.Author.ToListAsync();
        }
    }
}
