using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFSummary.Models
{
    //[Table("Blogs")]
   
    public class Blog
    {
        //[Key] ==================> for making primary key
        public int BlogId { get; set; }

        // [Column("BlogUrl")]  ===============> //for naming the url to blogurl in DB
        //[Column(TypeName = "varcahr(200)")]  ============> for modify the datatype of the column in DB
        //[Comment("Blog URL")] // =============> for adding comment to the column in DB
        public string Url { get; set; }

        public int Rating { get; set; }

        public DateTime CreatedOn { get; set; }
        //[NotMapped]
        public List<Post> Posts { get; set; } = new();


    }
}
