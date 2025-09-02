using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFRelationShips.Models
{
    public class BlogImage
    {
        public int Id { get; set; }
        public string Image { get; set; }

        public string Caption { get; set; }
        public int BlogId { get; set; }
        // used in case of ForeignKey attribute not as famous naming convention
        //[ForeignKey("BlogId")]
        public Blog Blog { get; set; }
    }
}
