using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF01.Model
{
    internal class Book
    {
        public int Id  { get; set; }
        public string Title { get; set; }
        public String ISBN { get; set; }
        public DateTime PublishedYear { get; set; }
    }
}
