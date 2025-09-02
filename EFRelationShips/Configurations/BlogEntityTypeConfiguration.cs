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
    internal class BlogEntityTypeConfiguration : IEntityTypeConfiguration<Blog>
    {
        public void Configure(EntityTypeBuilder<Blog> builder)
        {
            // One-to-One relationship between Blog and BlogImage in fluent API =====> best practice
            builder
                .HasOne(b => b.BlogImage)
                .WithOne(bi => bi.Blog)
                .HasForeignKey<BlogImage>(bi => bi.BlogId);


            // One-to-Many relationship between Blog and Post in fluent API =====> best practice

            builder
                .HasMany(b => b.Posts)
                .WithOne();

            #region Indexing

            // making index for url column 

            //builder
            //    .HasIndex(b => b.Url);

            // for composite index 

            //builder
            //    .HasIndex(b => new { b.Url, b.BlogImage });

            //builder
            //    .HasIndex(b => b.Url)
            //    .IsUnique(); // for unique index

            //builder
            //    .HasIndex(b => b.Url)
            //    .HasDatabaseName("Index_Url"); // to change the name of the index from IX_Blogs_Url to Index_Url

            //builder
            //    .HasIndex(b => b.Url)
            //    .HasFilter("[Url IS NOT NULL]");  // to make index for non null values only in sql server


            //builder
            //    .HasIndex(b => b.Url)
            //    .IsUnique()
            //    .HasFilter(null); // to make unique index for non null values  in sql server
            #endregion

            #region Sequence
            // Using : sequence to generate values for a property in the database (not identity column) shared across multiple tables
            // to create sequence in the database and use it to generate values for the BlogNumber property

            //builder
            //    .Property(b => b.BlogNumber)
            //    .HasDefaultValueSql("NEXT VALUE FOR BlogNumbers"); // to use the sequence to generate values for the BlogNumber property





            #endregion

        }


    }
}
