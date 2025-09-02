using EFWithLinQ.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFWithLinQ
{
    public class EFWithLinQContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source= . ;Initial Catalog=EFRWithLinq;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;");
            optionsBuilder.LogTo(message => Debug.WriteLine(message)).EnableSensitiveDataLogging();
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            //modelBuilder.ApplyConfigurationsFromAssembly(typeof(EFWithLinQContext).Assembly);
            // Configuring BookDto as a keyless entity
            modelBuilder.Entity<BookDto>(entity =>
            {
                entity.HasNoKey();
                entity.ToView(null);
            });
            // Global query filter to exclude soft-deleted books
            modelBuilder.Entity<Book>()
                .HasQueryFilter(b => !b.IsDeleted);

            //modelBuilder.Entity<Author>()
            //    .HasOne(a => a.nationality)
            //    .WithMany(n => n.Authors)
            //    .HasForeignKey(a => a.NationalityId)
            //    .OnDelete(DeleteBehavior.Restrict);  // Prevent cascade delete to avoid cycles or multiple cascade paths

            //modelBuilder.Entity<Author>()
            //    .HasOne(a => a.nationality)
            //    .WithMany(n => n.Authors)
            //    .HasForeignKey(a => a.NationalityId)
            //    .OnDelete(DeleteBehavior.SetNull); // Set foreign key to null on delete to avoid cycles or multiple cascade paths but because NationalityId is int, Author.NationalityId should be nullable int (int?)
        }

        public DbSet<Stock> Stocks { get; set; }

        public DbSet<Book> Books { get; set; }

        public DbSet<Author> Authors { get; set; }

        public DbSet<Nationality> Nationalities { get; set; }

        public DbSet<BookDto> BookDto
        {
            get; set;
        }
    }
}
