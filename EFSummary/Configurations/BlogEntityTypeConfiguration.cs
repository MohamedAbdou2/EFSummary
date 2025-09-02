using EFSummary.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Metadata.Conventions.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFSummary.Configurations
{
    internal class BlogEntityTypeConfiguration : IEntityTypeConfiguration<Blog>
    {
        public void Configure(EntityTypeBuilder<Blog> builder)
        {
            builder
                .ToTable("Blogs")
                .HasKey(b => b.BlogId);
            /****************************************************************************/
            // for naming the primary key
            //.HasName("blogskEY")
            /****************************************************************************/
            //for making composite primary key
            //builder.HasKey(b => new { b.BlogId, b.Url });
            /****************************************************************************/

            builder
                .Property(b => b.Url)
                .IsRequired()
                .HasMaxLength(500);

            //for datatype modification the url to blogurl in db
            //.HasColumnType("varchar = 200");
            /****************************************************************************/
            //for naming the url to blogurl in db
            //.HasColumnName("blogurl");
            /****************************************************************************/
            //for adding comment to the column in db
            //.HasComment("Blog URL");
            /****************************************************************************/

            // for default value
            //fluent api approach best approach for default value in db
            //builder
            //     .Property(b => b.Rating)
            //     .HasDefaultValue(2);

            /****************************************************************************/
            //for default value as sql query

            //builder
            //    .Property(b => b.CreatedOn)
            //    .HasDefaultValueSql("GETDATE()");





        }
    }
}
