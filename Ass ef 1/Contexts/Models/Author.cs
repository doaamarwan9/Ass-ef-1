using System;
using System.Collections.Generic;
using System.Text;

namespace Ass_ef_1.Contexts.Models
{
    internal class Author
    {
        public int id { get; set; }
        public string ? firstName { get; set; }
        public string? lastName { get; set; }

        public string? email { get; set; }  
        public string ? shortBiograghy { get; set; }

        public DateTime dateOfBirth { get; set; }
    }
}
