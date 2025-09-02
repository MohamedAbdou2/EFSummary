using EFSummary.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFSummary.Configurations
{
    public class AuthorEntityTypeConfiguration : IEntityTypeConfiguration<Author>
    {
        public void Configure(EntityTypeBuilder<Author> builder)
        {
            
            builder
                .ToTable("Authors")
                .HasKey(a => a.Id);
            builder
                .Property(a => a.FirstName)
                .IsRequired()
                .HasMaxLength(50);
            builder
                .Property(a => a.LastName)
                .IsRequired()
                .HasMaxLength(50);
            builder
                .Property(a => a.DisplayName)
                .HasComputedColumnSql("[LastName] + ',' + [FirstName]"); // SQL to concatenate FirstName and LastName
        }
    }
}
