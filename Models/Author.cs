using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCoreAssignment01.Models
{
    internal class Author
    {

        public int Id { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName{ get; set; } = null!;
        public string EmailAddress { get; set; } = null!;
        public string ShortBiography { get; set; } = null!;

        public DateOnly DOB { get; set; }








    }
}
