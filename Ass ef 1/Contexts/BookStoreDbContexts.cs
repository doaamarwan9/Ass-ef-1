using Ass_ef_1.Contexts.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Ass_ef_1.Contexts
{
    internal class BookStoreDbContexts : DbContext
    {
        public BookStoreDbContexts () : base()
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) {

            optionsBuilder.UseSqlServer("server = .; DataBase = bookStoreDb ; trusted_Connection = true ; trustServerCertificate = true ");
        
        }

        public DbSet <Book> books { get; set; }
        public DbSet<Author> authors { get; set; }
        public DbSet<Category> categories { get; set; }

    }
}
