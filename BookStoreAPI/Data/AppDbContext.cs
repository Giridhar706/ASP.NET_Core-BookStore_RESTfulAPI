using BookStoreAPI.Models;

namespace BookStoreAPI.Data
{
    public class AppDbContext
    {
        public List<Author> Authors { get; set; }
        public List<Book> Books { get; set; }

        public AppDbContext()
        {
            Authors = new List<Author>
            {
                new Author { Id = 1, Name = "J.K. Rowling" },
                new Author { Id = 2, Name = "George Orwell" }
            };

            Books = new List<Book>
            {
                new Book
                {
                    Id = 1,
                    Title = "Harry Potter",
                    AuthorId = 1,
                    PublicationYear = 1997
                },
                new Book
                {
                    Id = 2,
                    Title = "1984",
                    AuthorId = 2,
                    PublicationYear = 1949
                }
            };
        }
    }
}