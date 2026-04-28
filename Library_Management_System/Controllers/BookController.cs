using AutoMapper;
using Library_Management_System.Data;
using Library_Management_System.DTO.Book;
using Library_Management_System.DTO.Category;
using Library_Management_System.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Library_Management_System.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookController : ControllerBase
    {
        private readonly ApplicationDBContext _context;
        private readonly IMapper _mapper;
        // Dependency injection of the database context
        public BookController(ApplicationDBContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var books = await _context.Books.ToListAsync();
            var bookDTOs = _mapper.Map<List<GetBookDto>>(books);
            return Ok(bookDTOs);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetId(Guid id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null)
            {
                return NotFound();
            }
            return Ok(book);
        }

        [Authorize(Roles = "Admin,Librarian")]
        [HttpPost]
        public async Task<IActionResult> AddBook([FromForm] CreateBookDto book)
        {
            var newBook = _mapper.Map<Book>(book);
            await _context.Books.AddAsync(newBook);
            await _context.SaveChangesAsync();
            return Ok(newBook);
        }

        [Authorize(Roles = "Admin,Librarian")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBook(Guid id, [FromForm] UpdateBookDto updateBook)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null)
            {
                return NotFound();
            }
            book.Title = updateBook.Title;
            book.Description = updateBook.Description;
            book.UpdatedAt = DateTime.Now;
            book.TotalCopies = updateBook.TotalCopies;
            book.ISBN = updateBook.ISBN;
            book.PublicationYear = updateBook.PublicationYear;
            book.Price = updateBook.Price;

            _context.Books.Update(book);
            await _context.SaveChangesAsync();
            return Ok(updateBook);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null)
            {
                return NotFound();
            }
            book.IsDeleted = true;
            _context.Books.Update(book); // No Await in update
            await _context.SaveChangesAsync();
            return Ok(book);
        }

        [HttpGet("GetAvailableBooks")]
        public async Task<IActionResult> GetAvailableBooks()
        {
            var books = await _context.Books.Where(c => c.AvailableCopies > 0).ToListAsync();
            return Ok(books);

        }

        [HttpGet("SearchByTitle")]
        public async Task<IActionResult> GetBooksByTitle()
        {
            var books = await _context.Books.Where(c => c.AvailableCopies > 0).ToListAsync();
            return Ok(books);

        }
    }
}
