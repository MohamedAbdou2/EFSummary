using EFSummary.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFSummary
{
    #region Scaffolding in db First Approach
    //in package manager console use this command :
    //scaffold-dbContext 'Data Source= . ;Initial Catalog=EFSummaryHH;' Microsoft.EntityFrameworkCore.SqlServer  ===> will scaffold all tables
    //scaffold-dbContext 'Data Source= . ;Initial Catalog=EFSummaryHH;' Microsoft.EntityFrameworkCore.SqlServer -Tables Blogs  ====> will scaffold table blogs only
    // //                           //                  ///                        //     -OutputDir Models -ContextDir Data  ==> will scaffold the tables in models and context in data folder
    //             ///              ///                      // ////// //                -Context ApplicationDbContext ===> will rename the context as you give it
    //  //       ///              //               //              //                -DataAnnotations ==> while scaffolding will make the default DataAnnotations not the fluentApi
    #endregion
    public class ApplicationDbContext : DbContext
    {
        //public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        //    : base(options)
        //{

        //}

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source= . ;Initial Catalog=EFSummaryHH;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;");
            optionsBuilder.LogTo(message => Debug.WriteLine(message)).EnableSensitiveDataLogging();
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<AuditEntry>();
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
            //fore Igonring entity through migrations
            //modelBuilder.Ignore<Post>();
            /******************************************************************************/
            //Execlude entity from migrations
            //modelBuilder.Entity<Blog>().ToTable("Blogs",b=>b.ExcludeFromMigrations());
            /******************************************************************************/
            //making schema as default schema
           // modelBuilder.HasDefaultSchema("blogging");
            /******************************************************************************/
            

        }


        public DbSet<Blog> Blogs { get; set; }

        public DbSet<Author> Authors { get; set; }

        public DbSet<Category> Categories { get; set; }



    }
}
