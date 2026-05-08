using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Tekken.Models;

namespace Tekken.Data
{
    public class TekkenContext : DbContext
    {
        public TekkenContext (DbContextOptions<TekkenContext> options)
            : base(options)
        {
        }

        public DbSet<Tekken.Models.Character> Character { get; set; } = default!;
    }
}
