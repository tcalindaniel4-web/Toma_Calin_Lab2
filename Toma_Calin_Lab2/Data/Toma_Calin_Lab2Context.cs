using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Toma_Calin_Lab2.Models;

namespace Toma_Calin_Lab2.Data
{
    public class Toma_Calin_Lab2Context : DbContext
    {
        public Toma_Calin_Lab2Context (DbContextOptions<Toma_Calin_Lab2Context> options)
            : base(options)
        {
        }

        public DbSet<Toma_Calin_Lab2.Models.Book> Book { get; set; } = default!;
        public DbSet<Toma_Calin_Lab2.Models.Publisher> Publisher { get; set; } = default!;
        public DbSet<Toma_Calin_Lab2.Models.Author> Author { get; set; } = default!;
        public DbSet<Toma_Calin_Lab2.Models.Category> Category { get; set; } = default!;
        public DbSet<Toma_Calin_Lab2.Models.BookCategory> BookCategory { get; set; } = default!;
    }
}
