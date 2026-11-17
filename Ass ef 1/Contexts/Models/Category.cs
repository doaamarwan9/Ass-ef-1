using System;
using System.Collections.Generic;
using System.Text;

namespace Ass_ef_1.Contexts.Models
{
    internal class Category
    {
        public int id { get; set; }
        string? name { get; set; }
        string? description { get; set; }

         bool isActive { get; set; }
    }
}
