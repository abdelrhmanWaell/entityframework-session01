using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCoreAssignment01.Models
{
    internal class Book
    {

        public int Id { get; set; }
        public string Title { get; set; } = null!;

        public string ISBNNumber { get; set; } = null!;

        public decimal Price { get; set; }

        public int NumberOfPages { get; set; }

        public bool Stock { get; set; }

        public int YearPublished { get; set; } 









    }
}
