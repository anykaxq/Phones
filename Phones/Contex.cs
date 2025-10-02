using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Phones.Models;



namespace Phones
{
    public class Context : DbContext
    {
        public Context(DbContextOptions<Context> options) : base(options) { }
        public Context() { }

        public DbSet<Brand> Brands => Set<Brand>();
        public DbSet<Phone> Phones => Set<Phone>();
        public DbSet<Review> Reviews => Set<Review>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(@"Server=(localdb)\MSSQLLocalDB;Database=PhonesDb;Trusted_Connection=True;MultipleActiveResultSets=true");
            }
        }
    }
}