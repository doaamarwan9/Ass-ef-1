using System;
using System.Collections.Generic;
using System.Text;

namespace Ass_ef_1.Contexts.Models
{
    internal class Book
    {
        public int Bookid { get; set; }
        public int ISBN { get; set; }

        public string? Title { get; set; }

        public int pages { get; set; }
        public decimal price { get; set; }

        public bool instock { get; set; }

    }
}
