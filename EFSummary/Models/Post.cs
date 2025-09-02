using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFSummary.Models
{
    //[Table("Posts",Schema ="Blogging")]
    public class Post
    {
        public int PostId { get; set; }

        public string Title { get; set; }
        public string Content { get; set; }

        public Blog Blog { get; set; }
    }
}
