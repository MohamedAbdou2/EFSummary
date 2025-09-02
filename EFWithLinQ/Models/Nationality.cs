using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFWithLinQ.Models
{
    public class Nationality
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<Author> Authors { get; set; }
    }
}
