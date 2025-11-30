using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using myFirstAPI.Models;

namespace myFirstAPI.Data
{
    public class FirstAPIContext: DbContext
    {
        public FirstAPIContext(DbContextOptions options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Book>().HasData(
                new Book { ID = 1, Title = "The Hobbit", Author = "J.R.R. Tolkien", YearPublished = 1937 },
                new Book { ID = 2, Title = "The Great Gatsby", Author = "F. Scott Fitzgerald", YearPublished = 1925 },
                new Book { ID = 3, Title = "Dune", Author = "Frank Herbert", YearPublished = 1965 },
                new Book { ID = 4, Title = "The Catcher in the Rye", Author = "J.D. Salinger", YearPublished = 1951 },
                new Book { ID = 5, Title = "Brave New World", Author = "Aldous Huxley", YearPublished = 1932 },
                new Book { ID = 6, Title = "The Lord of the Rings", Author = "J.R.R. Tolkien", YearPublished = 1954 },
                new Book { ID = 7, Title = "To Kill a Mockingbird", Author = "Harper Lee", YearPublished = 1960 },
                new Book { ID = 8, Title = "1984", Author = "George Orwell", YearPublished = 1949 },
                new Book { ID = 9, Title = "Pride and Prejudice", Author = "Jane Austen", YearPublished = 1813 },
                new Book { ID = 10, Title = "Harry Potter and the Philosopher's Stone", Author = "J.K. Rowling", YearPublished = 1997 }

                );
        }

        public DbSet<Book> Books {  get; set; }


    }
}
