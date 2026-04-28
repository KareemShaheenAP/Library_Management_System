using AutoMapper;
using Library_Management_System.Data;
using Library_Management_System.DTO.Author;
using Library_Management_System.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Library_Management_System.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthorController : ControllerBase
    {
        private readonly ApplicationDBContext _context;
        private readonly IMapper _mapper;

        public AuthorController(ApplicationDBContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        [Authorize(Roles = "User,Admin,Librarian")]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var authors = await _context.Authors.Where(b=> b.IsDeleted == false).ToListAsync();
            var authorsDto = _mapper.Map<List<GetAuthorDto>>(authors);
            return Ok(authorsDto);
        }
        [Authorize(Roles = "User,Admin,Librarian")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetId(Guid id)
        {
            var author = await _context.Authors.FindAsync(id);
            if (author == null)
            {
                return NotFound();
            }
            return Ok(author);
        }

        [Authorize(Roles = "Admin,Librarian")]
        [HttpPost]
        public async Task<IActionResult> AddAuthor([FromForm] CreateAuthorDto author)
        {
            var newAuthor = _mapper.Map<Author>(author);
            newAuthor.CreatedBy = User.Identity?.Name;
            newAuthor.CreatedAt = DateTime.UtcNow;
            await _context.Authors.AddAsync(newAuthor);
            await _context.SaveChangesAsync();
            return Ok(newAuthor);
        }

        [Authorize(Roles = "Admin,Librarian")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBook(Guid id, [FromForm] UpdateAuthorDto updateAuthor)
        {
            var author = await _context.Authors.FindAsync(id);
            if (author == null)
            {
                return NotFound();
            }
            author.FirstName = updateAuthor.FirstName;
            author.LastName = updateAuthor.LastName;
            author.UpdatedAt = DateTime.UtcNow;
            author.UpdatedBy = User.Identity?.Name;
            author.Biography = updateAuthor.Biography;
            author.DateOfBirth = updateAuthor.DateOfBirth;
            author.Nationality = updateAuthor.Nationality;
            
            _context.Authors.Update(author);
            await _context.SaveChangesAsync();
            return Ok(updateAuthor);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var author = await _context.Authors.FindAsync(id);
            if (author == null)
            {
                return NotFound();
            }
            author.IsDeleted = true;
            author.DeletedAt = DateTime.UtcNow;
            author.DeletedBy = User.Identity?.Name;

            _context.Authors.Update(author); // No Await in update
            await _context.SaveChangesAsync();
            return Ok(author);
        }
        [Authorize(Roles = "User,Admin,Librarian")]
        [HttpGet("GetByAuhorBook/{id}/books")]
        public async Task<IActionResult> GetBookByAuthor(Guid id)
        {
            var authorBooks = await _context.Books.Where(b => b.AuthorId == id && b.IsDeleted == false).ToListAsync();
            return Ok(authorBooks);
        }
    }
}
