using EFWithLinQ.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;

namespace EFWithLinQ
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var context = new EFWithLinQContext();
            // select all data from table 
            //var stocks  = context.Stocks.ToList();
            //foreach (var stock in stocks)
            //{
            //    Console.WriteLine($"{stock.Id} - {stock.Name} - {stock.Balance}");
            //}
            /*==========================================================================*/
            //select one item from table

            //var stock = context.Stocks.Find(50); // find by primary key
            //Console.WriteLine($"{stock.Id} - {stock.Name} - {stock.Balance}");

            /*==========================================================================*/
            //select single item from table
            //var stock = context.Stocks.Single();  // if more than one item found it will throw exception or if no item found it will throw exception
            // Console.WriteLine($"{stock.Id} - {stock.Name} - {stock.Balance}");

            //var stock = context.Stocks.Single(m=> m.Id == 50); // i must know that only one item will be found contain Id = 50 or it will throw exception
            //Console.WriteLine($"{stock.Id} - {stock.Name} - {stock.Balance}");

            // var stock = context.Stocks.SingleOrDefault(m => m.Id == 500); // if no item found it will return null if more than one item found it will throw exception
            //if (stock != null)
            //Console.WriteLine($"{stock.Id} - {stock.Name} - {stock.Balance}");
            // else
            //Console.WriteLine("No item found");

            // if i am sure that only item only of my condition use single or singleOrDefault else be far from them use first or firstOrDefault

            /*==========================================================================*/

            // var stock = context.Stocks.First(); // return first item in table if no item found it will throw exception
            //Console.WriteLine($"{stock.Id} - {stock.Name} - {stock.Balance}");

            //var stock2 = context.Stocks.First(m => m.Id == 50); // return first item that match my condition if no item found it will throw exception
            //Console.WriteLine($"{stock2.Id} - {stock2.Name} - {stock2.Balance}");

            //var stock3 = context.Stocks.FirstOrDefault(m => m.Id == 500); // return first item that match my condition if no item found it will return null
            //if (stock3 != null)
            //  Console.WriteLine($"{stock3.Id} - {stock3.Name} - {stock3.Balance}");
            //else
            //  Console.WriteLine("No item found");
            /*==========================================================================*/

            //var LastStock = context.Stocks.OrderBy(m=>m.Id).Last(); // return last item in table if no item found it will throw exception but should order first the data

            //Console.WriteLine($"{LastStock.Id} - {LastStock.Name} - {LastStock.Balance}");

            //var LastStock2 = context.Stocks.OrderBy(m => m.Id).Last(m => m.Id < 50); // return last item that match my condition if no item found it will throw exception but should order first the data
            //Console.WriteLine($"{LastStock2.Id} - {LastStock2.Name} - {LastStock2.Balance}");

            //var LastStock3 = context.Stocks.OrderBy(m => m.Id).LastOrDefault(m => m.Id < 500); // return last item that match my condition if no item found it will return null but should order first the data
            //if (LastStock3 != null)
            //    Console.WriteLine($"{LastStock3.Id} - {LastStock3.Name} - {LastStock3.Balance}");
            //else
            //    Console.WriteLine("No item found");

            /*==========================================================================*/
            // select data according to condition
            // var stocks = context.Stocks.Where(m => m.Balance > 5).ToList(); // filter data according to condition on data base side then bring it to application side
            //foreach (var stock in stocks)
            ///{
            //   Console.WriteLine($"{stock.Id} - {stock.Name} - {stock.Balance}");
            //}

            /*==========================================================================*/

            // ANY , ALL 

            //var isAny = context.Stocks.Any(m => m.Balance > 5); // return true if any item match my condition else return false
            //Console.WriteLine(isAny);

            //var isAll = context.Stocks.All(m => m.Balance > 5); // return true if all items match my condition else return false
            //Console.WriteLine(isAll);

            /*==========================================================================*/
            // append and prepend
            // add item to the end of the list in application side not in database side in client side only 
            //var stocks = context.Stocks.Where(m => m.Balance > 5).ToList().Append(new Models.Stock { Id = 0, Name = "Appended Stock", Balance = 100 }); // adding at last of the list prepend is the opposite
            //foreach (var stock in stocks)
            //{
            //    Console.WriteLine($"{stock.Id} - {stock.Name} - {stock.Balance}");
            //}

            /*==========================================================================*/

            // Average , Count , Sum

            //var average = context.Stocks.Where(m=>m.Balance>5).Average(m => m.Balance); // calculate average of balance column on database side
            //Console.WriteLine(average.ToString());

            //var count = context.Stocks.Count(m => m.Balance > 5); // count number of items that match my condition on database side
            //Console.WriteLine(count.ToString());

            // the number of count that retrieved greater than integer max value it will throw exception so use longcount

            //var count = context.Stocks.LongCount(m => m.Balance > 5); // count number of items that match my condition on database side
            //Console.WriteLine(count.ToString());

            //var sum = context.Stocks.Where(m => m.Balance > 5).Sum(m => m.Balance); // calculate sum of balance column that match my condition on database side

            //Console.WriteLine(sum.ToString());

            /*==========================================================================*/

            // Min , Max
            //var min = context.Stocks.Min(m => m.Balance); // get minimum value of balance column on database side
            //Console.WriteLine(min.ToString());
            //var max = context.Stocks.Max(m => m.Balance); // get maximum value of balance column on database side
            //Console.WriteLine(max.ToString());
            /*==========================================================================*/
            // order by , order by descending , then by , then by descending
            //var stocks = context.Stocks
            //    .Where(m => m.Balance > 5)
            //    .OrderBy(m => m.Balance) // order by balance ascending
            //    .ThenBy(m => m.Name) // then by name ascending
            //    .ToList();

            //foreach (var stock in stocks)
            //    {
            //    Console.WriteLine($"{stock.Id} - {stock.Name} - {stock.Balance}");
            //}

            /*==========================================================================*/
            //select specific columns
            //var stocks = context.Stocks.Select(m => new { m.Name, m.Balance }).ToList(); // select specific columns
            //foreach (var stock in stocks)
            //{
            //    Console.WriteLine($"{stock.Name} - {stock.Balance}");
            //}

            // so we can use select to project data to another type  if we want to select specific columns and map them to another type 
            //var stocks = context.Stocks
            //    .Where(m => m.Balance > 5)
            //    .OrderBy(m => m.Balance)
            //    .Select(m => new Models.StockDTO { StockName = m.Name, StockBalance = m.Balance }) // project to another type
            //    .ToList();

            //foreach (var stock in stocks)
            //{
            //    Console.WriteLine($"{stock.StockName} - {stock.StockBalance}");
            // 
            //}
            /*==========================================================================*/

            //distinct - remove duplicate items
            //var stocks = context.Stocks
            //    .Where(m => m.Balance > 5)
            //    .OrderBy(m => m.Balance)
            //    .Select(m => new { m.Name, m.Balance }) // select specific columns
            //    .Distinct() // remove duplicate items
            //    .ToList();
            //foreach (var stock in stocks)
            //{
            //    Console.WriteLine($"{stock.Name} - {stock.Balance}");
            //}
            // when using distinct it will compare all columns that selected so if you select all columns and there are many columns
            // it is better to use distinct after select to reduce the number of items to be compared

            /*==========================================================================*/
            // take - skip
            //var stocks = GetStocks(2,10);
            //foreach (var stock in stocks)
            //{
            //    Console.WriteLine(stock.Id);
            //}

            // Using it them in pagination

            // function related to pagination using take and skip
            //public static List<Stock> GetStocks(int pageNumber,int pageSize) { 
            //    var context = new EFWithLinQContext();
            //    return context.Stocks.Skip((pageNumber-1) * pageSize).Take(pageSize).ToList();

            //}

            /*==========================================================================*/

            // GroupBy

            //var Industries = context.Stocks
            //    .GroupBy(m => m.Industry) // group by industry
            //    .Select(m => new { Name = m.Key, StockCount = m.Count(), BalanceSum = m.Sum(m => m.Balance) , BalanceAvg = m.Average(m=>m.Balance) }) // project to another type
            //    .OrderByDescending(m => m.StockCount); // order by stock count descending

            //foreach (var industry in Industries)
            //    {
            //    Console.WriteLine($"{industry.Name} - {industry.StockCount} - {industry.BalanceSum} - {industry.BalanceAvg}");
            //}

            /*==========================================================================*/
            //Inner Join Using .join Extension method

            //var books = context.Books
            //    .Join(context.Authors, // second table
            //    book => book.AuthorId, // foreign key in first table
            //    author => author.Id, // primary key in second table
            //    (book, author) => new // result selector
            //    {
            //        BookName = book.Name,
            //        AuthorName = author.Name,
            //        AuthorNationalityId = author.NationalityId
            //    })
            //    .Join(context.Nationalities, // third table
            //            book => book.AuthorNationalityId, // foreign key in first table that is the result of previous join as anonymous type
            //            nationality => nationality.Id, // primary key in second table
            //            (book, nationality) => new // result selector
            //            {
            //                book.BookName,
            //                book.AuthorName,
            //                AuthorNationality = nationality.Name
            //            }

            //    );




            //foreach (var item in books)
            //    {
            //    Console.WriteLine($"{item.BookName} - {item.AuthorName} - {item.AuthorNationality}");
            //}

            /*==========================================================================*/
            //left join using .GroupJoin extension method

            //var books = context.Books
            //    .Join(context.Authors, // second table
            //    book => book.AuthorId, // foreign key in first table
            //    author => author.Id, // primary key in second table
            //    (book, author) => new // result selector
            //    {
            //        BookName = book.Name,
            //        AuthorName = author.Name,
            //        AuthorNationalityId = author.NationalityId
            //    })
            //    .GroupJoin(context.Nationalities, // third table
            //            book => book.AuthorNationalityId, // foreign key in first table that is the result of previous join as anonymous type
            //            nationality => nationality.Id, // primary key in second table
            //            (book, nationality) => new // result selector
            //            {
            //               Book = book,
            //               Nationality = nationality
            //            }

            //    ).SelectMany(
            //        b=> b.Nationality.DefaultIfEmpty(), // to make it left join
            //        (b,n) => new { b.Book, Nationality = n }

            //        );
            //foreach (var item in books)
            //{
            //    Console.WriteLine($"{item.Book.BookName} - {item.Book.AuthorName} - {item.Nationality?.Name}");
            //}

            /*==========================================================================*/
            // inner join and left join using query syntax
            //var books = (from b in context.Books
            //           join a in context.Authors
            //            on b.AuthorId equals a.Id
            //            join n in context.Nationalities
            //            on a.NationalityId equals n.Id into authorNationality // to make it left join
            //            from an in authorNationality.DefaultIfEmpty() // to make it left join
            //            select new
            //            {
            //                BookName = b.Name,
            //                AuthorName = a.Name,
            //                AuthorNationality = an != null ? an.Name

            //            } ).ToList();

            //foreach (var item in books)
            //{
            //    Console.WriteLine($"{item.BookName} - {item.AuthorName} - {item.AuthorNationality}");
            //}


            /*==========================================================================*/
            //Tracking and NoTracking
            //var stock = context.Stocks.FirstOrDefault(m=>m.Id == 50);
            //stock.Balance += 100;
            //context.SaveChanges(); // will update the stock with id 50 because it is being tracked by default

            // to disable tracking use asnotracking  will improve performance when we are sure that we will not update or delete any data 

            //var stock = context.Stocks.AsNoTracking().FirstOrDefault(m => m.Id == 50);
            //stock.Balance += 100;
            //context.SaveChanges();

            // changing tracking behavior globally for context 

            //context.ChangeTracker.QueryTrackingBehavior = QueryTrackingBehavior.NoTracking;
            //var stock = context.Stocks.FirstOrDefault(m => m.Id == 50);
            //stock.Balance += 100;
            //stock.Balance -= 100;
            //context.SaveChanges(); // will not update the stock with id 50 because we changed the tracking behavior to no tracking globally for context

            // trackers 
            //var stock = context.Stocks.AsNoTracking().FirstOrDefault(m => m.Id == 50);
            //stock.Balance += 100;
            //var entries = context.ChangeTracker.Entries(); // get all tracked entities in context
            //foreach (var entry in entries)
            //{
            //    Console.WriteLine($"{entry.Entity.GetType().Name} - {entry.State}"); // get entity type and its state (added, modified, deleted, unchanged)
            //}

            /*==========================================================================*/

            //Eager Loading 

            //var book = context.Books.FirstOrDefault(m => m.Id == 2); // will not load author
            //Console.WriteLine($"{book.Name} - {book.Price} - {book.AuthorId} - {book.Author.Name}"); // author will be null because it is not loaded

            //var book2 = context.Books.Include(m => m.Author).ThenInclude(m => m.nationality).FirstOrDefault(m => m.Id == 2); // will load author and nationality
            //Console.WriteLine($"{book2.Name} - {book2.Price} - {book2.AuthorId} - {book2.Author.Name} - {book2.Author.nationality.Name} "); // author will be loaded because we used include

            // As result we can use eager loading but to be careful because it will load all related data and may cause performance issues if there are many related data
            /*==========================================================================*/
            // Explicit Loading  ==> load related data on demand

            //var book = context.Books.FirstOrDefault(m => m.Id == 2); // will not load author
            //Console.WriteLine($"{book.Name} - {book.Price} - {book.AuthorId} - {book.Author?.Name}"); // author will be null because it is not loaded

            //context.Entry(book).Reference(m => m.Author).Load(); // load author explicitly
            //Console.WriteLine($"{book.Name} - {book.Price} - {book.AuthorId} - {book.Author?.Name}"); // author will be loaded because we used explicit loading

            //context.Entry(book.Author).Reference(m => m.nationality).Load();
            //Console.WriteLine($"{book.Name} - {book.Price} - {book.AuthorId} - {book.Author?.Name} - {book.Author?.nationality} ");

            //For collection navigation properties use collection instead of reference
            //var author = context.Authors.FirstOrDefault(m => m.Id == 1); // will not load books
            //Console.WriteLine($"{author.Name} - {author.NationalityId} - {author.Books?.Count}"); // books will be null because it is not loaded
            //context.Entry(author).Collection(m => m.Books).Load(); // load books explicitly
            //Console.WriteLine($"{author.Name} - {author.NationalityId} - {author.Books?.Count}"); // books will be loaded because we used explicit loading
            //foreach (var book in author.Books)
            //{
            //    Console.WriteLine($"{book.Name} - {book.Price} - {book.AuthorId}");
            //}


            // As result we can use explicit loading to load related data on demand and it is better than eager loading because it will not load all related data and may cause performance issues if there are many related data

            /*==========================================================================*/
            // Lazy Loading ==> load related data when it is accessed for the first time
            // simplest way to enable lazy loading is to make navigation properties virtual and install Microsoft.EntityFrameworkCore.Proxies package and enable it in OnConfiguring method by using UseLazyLoadingProxies method
            //var book = context.Books.FirstOrDefault(m => m.Id == 2); // will not load author
            //Console.WriteLine($"{book.Name} - {book.Price} - {book.AuthorId} - {book.Author?.Name}"); // author will be loaded when accessed for the first time because we used lazy loading

            //var author = context.Authors.FirstOrDefault(m => m.Id == 1); // will not load books
            //Console.WriteLine($"{author.Name} - {author.NationalityId} - {author.Books?.Count}"); // books will be loaded when accessed for the first time because we used lazy loading

            //foreach (var book in author.Books)
            //{
            //    Console.WriteLine($"{book.Name} - {book.Price} - {book.AuthorId}");
            // }
            // As result we can use lazy loading to load related data when it is accessed for the first time and it is better than eager loading because it will not load all related data and may cause performance issues if there are many related data

            /*==========================================================================*/
            // split queries and single query
            //var authors = context.Authors.Include(m => m.Books).ToList(); // will use single query by default to load authors and their books
            //foreach (var author in authors)
            //{
            //    Console.WriteLine($"{author.Name} - {author.Books.Count}");
            //    foreach (var book in author.Books)
            //    {
            //        Console.WriteLine($"    {book.Name} - {book.Price}");
            //    }
            //}

            //var authors2 = context.Authors.AsSplitQuery().Include(m => m.Books).ToList(); // will use split query to load authors and their books
            //foreach (var author in authors2)
            //{
            //    Console.WriteLine($"{author.Name} - {author.Books.Count}");
            //    foreach (var book in author.Books)
            //    {
            //        Console.WriteLine($"    {book.Name} - {book.Price}");
            //    }
            //}

            // As result we can use split query to load related data in multiple queries and it is better than single query because it will reduce the size of the result set and may improve performance if there are many related data
            // when using split query be careful because it may cause N+1 query problem if we are not careful in loading related data
            // N+1 query problem ==> when we load a collection of entities and for each entity we load a related collection of entities in separate queries
            // so if we have N entities in the first collection we will have N+1 queries to load all related data
            // so to avoid this problem we can use eager loading or explicit loading to load related data in a single query or in a controlled manner

            // if we need to change the default behavior of loading related data for the context we can use UseQuerySplittingBehavior method in OnConfiguring method
            // optionsBuilder.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery); // to make split query the default behavior for the context
            // optionsBuilder.UseQuerySplittingBehavior(QuerySplittingBehavior.SingleQuery); // to make single query the default behavior for the context
            // by default it is single query

            /*==========================================================================*/
            // select Data Using sql statements and stored procedures
            //var books = context.Books.FromSqlRaw("SELECT * FROM Books WHERE Price > {0}", 50).ToList(); // select data using raw sql query
            //foreach (var book in books)
            //{
            //    Console.WriteLine($"{book.Name} - {book.Price}");
            //}

            //var books2 = context.Books.FromSqlInterpolated($"SELECT * FROM Books WHERE Price > {50}").ToList(); // select data using interpolated sql query
            //foreach (var book in books2)
            //{
            //    Console.WriteLine($"{book.Name} - {book.Price}");
            //}

            //var books3 = context.Books.FromSqlRaw("EXEC [dbo].[GetAllBooks]").ToList(); // select data using stored procedure
            //foreach (var book in books3)
            //{
            //    Console.WriteLine($"{book.Name} - {book.Price}");
            //}

            // using join stored procedure with raw sql query

            //var books = context.BookDto.FromSqlRaw("EXEC [dbo].[GetAllBooksWithAuthors]").ToList(); // give us exception because the result set of the stored procedure does not match the entity type so to solve this problem we can use a keyless entity type 
            //foreach (var book in books)
            //{
            //    Console.WriteLine($"{book.Id} - {book.Name} - {book.AuthorName}");
            //}


            /*==========================================================================*/

            // Global Query Filters ==> to apply a filter to all queries for a specific entity type using HasQueryFilter method in OnModelCreating method instead of using where in every query
            //var books = context.Books.ToList(); // will not return deleted books because we applied a global query filter to exclude deleted books
            //foreach (var book in books)
            //{
            //    Console.WriteLine($"{book.Name} - {book.Price} - {book.IsDeleted}");

            //}
            //

            // to ignore global query filter for a specific query we can use IgnoreQueryFilters method

            //var books = context.Books.IgnoreQueryFilters().ToList(); // will return all books including deleted books because we ignored the global query filter
            //foreach (var book in books)
            //{
            //    Console.WriteLine($"{book.Name} - {book.Price} - {book.IsDeleted}");
            //}

            // As result we can use global query filters to apply a filter to all queries for a specific entity type and we can ignore it for a specific query if needed

            /*==========================================================================*/

            // Add new record and save it to database

            //var nationality = new Nationality
            //{
            //    Name = "somalin"
            //};

            //context.Nationalities.Add(nationality);
            //context.SaveChanges();

            //var nationalities = new List<Nationality>
            //{
            //    new Nationality { Name = "Iranian" },
            //    new Nationality { Name = "Libyan" },
            //    new Nationality { Name = "British" },
            //};

            //context.Nationalities.AddRange(nationalities);
            //context.SaveChanges();

            // add new author with related nationality  ==> to express how ef core deal with adding related data in case of there is relationship between entities through navigation properties

            //var author = new Author
            //{
            //    Name = "Flobatir",
            //    nationality = new Nationality { Name = "French" }


            //};

            //context.Authors.Add(author);
            //context.SaveChanges(); //




            /*==========================================================================*/
            // Update existing record and save changes to database == > there are more ways to update the data 

            // retrieve the entity from the database
            //var nationality = context.Nationalities.Find(3);

            //nationality.Name = "Libyan Updated";
            //context.SaveChanges(); // ef core track the entity and detect the changes and generate the update statement

            // another way to update the entity without retrieving it from the database first

            //var nationality = new Nationality { Id = 4, Name = "British Updated" }; // detached entity

            //context.Update(nationality); // attach the entity to the context and mark it as modified

            //context.SaveChanges(); // ef core generate the update statement

            // another way to update the entity without retrieving it from the database first

            //var Currentnationality = context.Nationalities.FirstOrDefault(m => m.Id == 4); // detached entity
            //var Newnationality = new Nationality { Id = 4 , Name = "British Updated" }; // detached entity

            //context.Entry(Currentnationality).CurrentValues.SetValues(Newnationality); // attach the entity to the context and mark it as modified

            //context.SaveChanges(); // ef core generate the update statement

            // if we want to update specific properties only we can use the following way to avoid updating all properties
            //var book = new Book { Id = 1, Price = 200}; // detached entity
            //context.Update(book);
            //context.Entry(book).Property(m => m.AuthorId).IsModified = false; // mark the property as modified
            //context.Entry(book).Property(m => m.IsDeleted).IsModified = false; // mark the property as modified
            //context.SaveChanges(); // ef core generate the update statement

            // there is update range method to update multiple entities at once

            //var books = context.Books.Where(m => !m.IsDeleted).ToList(); // retrieve the entities from the database
            //foreach (var book in books)
            //{
            //    book.IsDeleted = false; // modify the entities
            //}

            //context.Books.UpdateRange(books); // attach the entities to the context and mark them as modified

            //context.SaveChanges(); // ef core generate the update statement for each entity



            /*==========================================================================*/

            // Delete existing record and save changes to database ==> there are more ways to delete the data

            // retrieve the entity from the database and delete it

            //var nationality = context.Nationalities.Find(5);
            //context.Nationalities.Remove(nationality);
            //context.SaveChanges(); // ef core track the entity and generate the delete statement


            //delete range to delete multiple entities at once

            //var nationalities = context.Nationalities.Where(m => m.Id > 5).ToList(); // retrieve the entities from the database
            //context.Nationalities.RemoveRange(nationalities);
            //context.SaveChanges(); // ef core generate the delete statement for each entity


            // Delete Related Data 
            // in model creating we will change the default behavior of relationship to be like 

            /*==========================================================================*/

            // using transactions in ef core

            //using var transaction = context.Database.BeginTransaction(); // start a new transaction
            //try
            //{
            //    var nationality = new Nationality
            //    {
            //        Name = "Test Transaction"
            //    };
            //    context.Nationalities.Add(nationality);
            //    context.SaveChanges();
            //    // we can create save point to rollback to it if any error occurs after it
            //    transaction.CreateSavepoint("AfterInsertNationality1");

            //    var nationality2 = new Nationality
            //    {
            //        Name = "Test Transaction2"
            //    };
            //    context.Nationalities.Add(nationality2);
            //    context.SaveChanges();

            //    transaction.Commit();

            //}
            //catch (Exception ex)
            //{
            //    //transaction.Rollback(); // rollback the transaction if any error occurs
            //    transaction.RollbackToSavepoint("AfterInsertNationality1"); // rollback to the save point if any error occurs after it
            //    transaction.Commit(); // commit the transaction after rollback to save point
            //    Console.WriteLine(ex.Message);
            //}

            /*==========================================================================*/
            // save with sql statment and stored procedures
            //context.Database.ExecuteSqlRaw("INSERT INTO Nationalities (Name) VALUES ({0})", "Raw SQL Insert");

            // using stored procedure to insert data ===> be that stored procedure should not return any data

            //context.Database.ExecuteSqlRaw("EXEC [dbo].[nationalityAdding] {0}", "Stored Procedure Insert");


            /*==========================================================================*/

            // updates in ef7 and later

            //1- minby and maxby

            //var CheapestBook = context.Books.AsEnumerable().MinBy(m => m.Price); // get the book with the minimum price instead of using order by and then first or firstordefault
            //Console.WriteLine($"{CheapestBook.Name} - {CheapestBook.Price}");

            //var ExpensiveBook = context.Books.AsEnumerable().MaxBy(m => m.Price); // get the book with the maximum price instead of using order by descending and then first or firstordefault
            //Console.WriteLine($"{ExpensiveBook.Name} - {ExpensiveBook.Price}");

            // Note : AsEnumerable is used to bring the data to the client side and then apply the minby or maxby method because these methods are not supported in linq to sql
            // so from the prespective of performance it is not a good practice to use AsEnumerable because it will bring all data to the client side and then apply the minby or maxby method

            //2- ExecuteUpdate and ExecuteDelete ==> to perform bulk updates and deletes without retrieving the data from the database first

            //exectue delete example

            //context.Books.Where(m => m.IsDeleted).ExecuteDelete(); // delete all books that are marked as deleted without retrieving them from the database first

            // execute update example 

            //context.Books.Where(m => m.IsDeleted).ExecuteUpdate(m => m.SetProperty(b => b.IsDeleted, b => false)); // update all books that are marked as deleted to be not deleted without retrieving them from the database first


        }

    }
}
