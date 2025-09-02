using EFRelationShips.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFRelationShips
{
    public class EFRelationShipsContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source= . ;Initial Catalog=EFRelationShips;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;");
            optionsBuilder.LogTo(message => Debug.WriteLine(message)).EnableSensitiveDataLogging();
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(EFRelationShipsContext).Assembly);
            // Define a sequence for generating blog numbers starting from 1000 and incrementing by 1 each time it is used in the "shared" schema (used across multiple tables) in the database
            //modelBuilder.HasSequence<int>("BlogNumber", schema: "shared")
            //    .StartsAt(1000)
            //    .IncrementsBy(1);
        }
        public DbSet<Blog> Blogs { get; set; }

        public DbSet<Post> Posts { get; set; }

        public DbSet<Car> Cars { get; set; }
    }

}
