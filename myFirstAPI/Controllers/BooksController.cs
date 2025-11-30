//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;
//using myFirstAPI.Models;
//using System.Linq;

//namespace myFirstAPI.Controllers
//{
//    [Route("api/[controller]")] 
//    [ApiController]
//    public class BooksController : ControllerBase
//    {
//        static private List<Book> Books = new List<Book>
//        {   
//            new Book { ID = 1, Title = "The Hobbit", Author = "J.R.R. Tolkien", YearPublished = 1937 },
//            new Book { ID = 2,Title = "The Great Gatsby",Author = "F. Scott Fitzgerald", YearPublished = 1925},
//            new Book { ID = 3, Title = "Dune", Author = "Frank Herbert", YearPublished = 1965 },
//            new Book { ID = 4, Title = "The Catcher in the Rye", Author = "J.D. Salinger", YearPublished = 1951 },
//            new Book { ID = 5, Title = "Brave New World", Author = "Aldous Huxley", YearPublished = 1932 },
//            new Book { ID = 6, Title = "The Lord of the Rings", Author = "J.R.R. Tolkien", YearPublished = 1954 },
//            new Book { ID = 7,Title = "To Kill a Mockingbird",Author = "Harper Lee",YearPublished = 1960},
//            new Book { ID = 8,Title = "1984",Author = "George Orwell",YearPublished = 1949},
//            new Book { ID = 9,Title = "Pride and Prejudice",Author = "Jane Austen",YearPublished = 1813 },
//            new Book { ID = 10,Title = "Harry Potter and the Philosopher's Stone",Author = "J.K. Rowling",YearPublished = 1997 }
//        };

//        [HttpGet]
//        public ActionResult<List<Book>> getBooks()
//        {
//            return Ok(Books);

//        }

//        [HttpGet("{Id}")]
//        public ActionResult<Book> getBookById(int id)
//        {
//            if (id == null)
//            {
//                return NotFound();
//            }
//            return Ok(Books.FirstOrDefault(x => x.ID == id));
//        }

//        [HttpPost]
//        public ActionResult<Book> AddBook(Book newBook)
//        {
//            if (newBook == null)
//                return BadRequest();

//            Books.Add(newBook);

//            return CreatedAtAction(nameof(getBookById), new { id = newBook.ID }, newBook);
//        }

//        [HttpPut("{id}")]
//        public IActionResult UpdateBook(int id, Book updatedBook)
//        {
//            if(id == null)
//                return NotFound();

//            var oldBook = Books.FirstOrDefault(x => x.ID == id);

//            if (oldBook == null)
//                return NotFound();

//            oldBook.ID = updatedBook.ID;
//            oldBook.Title = updatedBook.Title;
//            oldBook.Author = updatedBook.Author;
//            oldBook.YearPublished = updatedBook.YearPublished;

//            Books.Add(oldBook);

//            return Ok(oldBook);
//        }

//        [HttpDelete("{id}")]
//        public IActionResult DeleteBook(int id)
//        {
//            if (id == null)
//                return NotFound();

//            var book = Books.FirstOrDefault(x => x.ID == id);

//            if (book == null)
//                return NotFound();

//            Books.Remove(book);

//            return NoContent();
//        }

//    }
//}
