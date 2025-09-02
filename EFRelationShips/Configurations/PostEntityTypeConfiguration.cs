using EFRelationShips.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFRelationShips.Configurations
{
    internal class PostEntityTypeConfiguration : IEntityTypeConfiguration<Post>
    {
        public void Configure(EntityTypeBuilder<Post> builder)
        {
            builder
                .HasKey(p => p.Id);

            // One-to-Many relationship between Blog and Post in fluent API =====> best practice
            //builder
            //    .HasOne(p => p.Blog)
            //    .WithMany(b => b.Posts);

            // in case of i put the foreign key in the Post class without navigation property to the Blog class 
            //builder
            //    .HasOne<Blog>()
            //    .WithMany(b => b.Posts)
            //    .HasForeignKey(p => p.BlogId);

            // Many-to-Many relationship between Post and Tag in fluent API =====> best practice
            //builder
            //    .HasMany(p => p.Tags)
            //    .WithMany(t => t.posts)
            //    .UsingEntity(j=>j.ToTable("PostTagsTest"));  // to change the name of the junction table from PostTag to PostTagsTest


        }

    }
}
