
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Bai7_MovieEFCore.Models;
using System.Collections.Generic;

namespace Bai7_MovieEFCore.Data
{
    public class Bai7_MovieEFCoreContext : IdentityDbContext
    {
        public Bai7_MovieEFCoreContext(
            DbContextOptions<Bai7_MovieEFCoreContext> options)
            : base(options)
        {
        }

        public DbSet<Genre> Genre { get; set; }

        public DbSet<Movie> Movie { get; set; }
    }
}
