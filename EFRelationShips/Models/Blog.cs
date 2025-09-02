using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFRelationShips.Models
{
    //[Index(nameof(Url))]   =====> for making index to url column
    //[Index(nameof(Url),IsUnique = true)]  ===========> for making unique index to url column
    //[Index(nameof(Url),nameof(BlogImage))] ====> for making composite index 
    //[Index(nameof(Url),Name = "Index_Url")] // =====> to change the name of the index from IX_Blogs_Url to Index_Url

    public class Blog
    {
        public int Id { get; set; }

        public int BlogNumber { get; set; }
        public string Url { get; set; }

        public BlogImage BlogImage { get; set; }

        public List<Post> Posts { get; set; }

    }
}
