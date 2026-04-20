namespace Ef01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using (var context = new AppDbContext())
            {
                // Ensure DB Created
                context.Database.EnsureCreated();

                Console.WriteLine("Database Created Successfully!");

                // Insert Sample Data
                var author = new Author
                {
                    FirstName = "Zaid",
                    LastName = "Tarek",
                    Email = "ziad@gmail.com",
                    Bio = "Egyptain Author",
                    DateOfBirth = new DateTime(1990, 5, 1)
                };

                var category = new Category
                {
                    Name = "Programming",
                    Description = "Books about programming",
                    IsActive = true
                };

                context.Authors.Add(author);
                context.Categories.Add(category);
                context.SaveChanges();

                var book = new Book
                {
                    Title = "C# Basics",
                    ISBN = "123456789",
                    Price = 200,
                    Pages = 300,
                    PublishedYear = 2023,
                    InStock = true,
                    AuthorId = author.Id,
                    CategoryId = category.Id
                };

                context.Books.Add(book);
                context.SaveChanges();

                Console.WriteLine("Sample Data Inserted!");
            }
        }
    }
}
