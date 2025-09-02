namespace EFRelationShips
{
    internal class Program
    {
        static void Main(string[] args)
        {
            SeedData();

        }

        public static void SeedData()
        {
            using var context = new EFRelationShipsContext();

            context.Database.EnsureCreated();

            var blog = context.Blogs.FirstOrDefault(b => b.Url == "WWW.GOOGLE.COM");
            if (blog == null)
                context.Blogs.Add(new Models.Blog { Url = "WWW.GOOGLE.COM" });

            context.SaveChanges();
        }
    }
}