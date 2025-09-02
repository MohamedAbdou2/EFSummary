using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFRelationShips.Models
{
    public class Post
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }

        public int BlogId { get; set; }
        
        public Blog Blog { get; set; }

        // Many to Many Relationship  ==> by default it will create a junction table with name PostTag in migration
        public ICollection<Tag> Tags { get; set; }

        //public List<PostTag> PostTags { get; set; }
    }
}
