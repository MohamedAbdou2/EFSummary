using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFSummary.Models
{
    public class Author
    {
        public int  Id { get; set; }

        [Required,MaxLength(50)]
        public string FirstName { get; set; }

        [Required, MaxLength(50)]
        public string LastName { get; set; }

        [Required,MaxLength(100)]

        public string DisplayName { get; set; }
        //public List<Blog> Blogs { get; set; }
    }
}
