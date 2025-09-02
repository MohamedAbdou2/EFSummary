using EFSummary.Models;
using Microsoft.Extensions.Options;

namespace EFSummary
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var _context = new ApplicationDbContext();

            _context.Database.EnsureCreated();

            //var author = new Author
            //{
            //    FirstName = "John",
            //    LastName = "Doe"
            //};

            //_context.Authors.Add(author);

            var category = new Category
            {
                Name = "Tech"
            };  

            _context.Categories.Add(category);
            _context.SaveChanges();



        }
    }
}
