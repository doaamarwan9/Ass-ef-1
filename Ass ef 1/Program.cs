using Ass_ef_1.Contexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
namespace Ass_ef_1
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            using BookStoreDbContexts dbcontext = new BookStoreDbContexts();
            await dbcontext.Database.MigrateAsync();
        }
    }
}
