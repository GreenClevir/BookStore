using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bookstore.Models
{
    public class BookStoreContext : DbContext
    {
        public DbSet<Orders> Orders { get; set; }
        public DbSet<Buyers> Buyers { get; set; }
        public DbSet<Authors> Authors { get; set; }
        public DbSet<Books> Books { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
            @"Server=DESKTOP-6PM31KF\SQLEXPRESS;
            Database=BookStoreDB;
            Encrypt=False;
            Trusted_Connection=True;
            TrustServerCertificate=True;");
        }

        public BookStoreContext()
        {
            Database.EnsureCreated();
        }
    }
}
