using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Bai7.Models;

namespace Bai7.Data
{
    public class Bai7Context : DbContext
    {
        public Bai7Context (DbContextOptions<Bai7Context> options)
            : base(options)
        {
        }

        public DbSet<Bai7.Models.Category> Category { get; set; } = default!;
        public DbSet<Bai7.Models.Product> Product { get; set; } = default!;
    }
}
