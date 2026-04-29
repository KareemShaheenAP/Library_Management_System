using AutoMapper;
using Library_Management_System.Data;
using Library_Management_System.DTO.Borrowing;
using Library_Management_System.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Library_Management_System.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BorrowingController : ControllerBase
    {
        private readonly ApplicationDBContext _context;
        private readonly IMapper _mapper;
        // Dependency injection of the database context
        public BorrowingController(ApplicationDBContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        // Get All Borrowings in case they are borrowed
        [Authorize(Roles = "Admin,Librarian")]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            //var borrowing = await _context.Borrowings.Include(b => b.Book).Include(b => b.User).Where(b => b.IsReturned == false).ToListAsync();
            var borrowing = await _context.Borrowings.Where(b => b.IsReturned == false).ToListAsync();
            var borrowingDTOs = _mapper.Map<List<GetBorrowingDto>>(borrowing);
            return Ok(borrowing);
        }

        [Authorize(Roles = "Admin,Librarian")]
        [HttpGet("GetBorrowingsById/{id}")]
        public async Task<IActionResult> GetBorrowingsById(string? id = null)
        {
            // current authenticated user id
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var isAdminOrLibrarian = User.IsInRole("Admin") || User.IsInRole("Librarian");

            // Prepare base query including navigation properties needed for DTO mapping
            IQueryable<Borrowing> query = _context.Borrowings
                .Include(b => b.User)
                .Include(b => b.Book);

            if (isAdminOrLibrarian)
            {
                // Admin/Librarian: if an id is provided, filter by that user id; otherwise return all
                if (!string.IsNullOrWhiteSpace(id))
                {
                    query = query.Where(b => b.UserId == id);
                }
            }
            else
            {
                // Regular user: only allow access to their own borrowings
                if (string.IsNullOrWhiteSpace(currentUserId))
                    return Forbid();

                if (!string.IsNullOrWhiteSpace(id) && id != currentUserId)
                    return Forbid();

                query = query.Where(b => b.UserId == currentUserId);
            }

            var borrowings = await query.ToListAsync();
            var borrowingsDto = _mapper.Map<List<GetBorrowingDto>>(borrowings);

            return Ok(borrowingsDto);
        }

        [Authorize(Roles = "Member,Admin,Librarian")]
        [HttpGet("GetMyBorrowings")]
        public async Task<IActionResult> GetMyBorrowings()
        {
            // current authenticated user id
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // Prepare base query including navigation properties needed for DTO mapping
            IQueryable<Borrowing> query = _context.Borrowings
                .Include(b => b.User)
                .Include(b => b.Book);

            if (string.IsNullOrWhiteSpace(currentUserId))
                return Forbid();

            query = query.Where(b => b.UserId == currentUserId);
            var borrowings = await query.ToListAsync();
            var borrowingsDto = _mapper.Map<List<GetBorrowingDto>>(borrowings);

            return Ok(borrowingsDto);
        }

        [Authorize(Roles = "Member,Admin,Librarian")]
        [HttpPost("BorrowBook")]
        public async Task<IActionResult> AddBorrowings([FromForm] CreateBorrowingDto borrowing)
        {
            var availableBooks = await _context.Books.FirstOrDefaultAsync(b =>
            b.AvailableCopies > 0 &&
            b.Id == borrowing.BookId); ;
            if (availableBooks != null)
            {
                var newBorrowing = _mapper.Map<Borrowing>(borrowing);
                newBorrowing.CreatedAt = DateTime.UtcNow;
                newBorrowing.CreatedBy = User.Identity?.Name;

                newBorrowing.BorrowDate = DateTime.UtcNow;
                newBorrowing.DueDate = DateTime.UtcNow.AddDays(14);
                newBorrowing.UserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                await _context.Borrowings.AddAsync(newBorrowing);
               
                // Decrease the available copies of the book
                availableBooks.AvailableCopies -= 1;

               // _context.Books.Update(availableBooks);
                await _context.SaveChangesAsync();
                return Ok(_mapper.Map<GetBorrowingDto>(newBorrowing));
            }
            else
            {
                return NotFound("Book is not available");
            }
        }

        [Authorize(Roles = "Admin,Librarian")]
        [HttpPut("UpdateBook/{id}/return")]
        public async Task<IActionResult> UpdateBorrowings(Guid id)
        {
            var borrowingBooks = await _context.Borrowings.FirstOrDefaultAsync(b => b.Id == id);
            if (borrowingBooks != null)
            {
                if (borrowingBooks.IsReturned == true)
                {
                    return NotFound("Book already returned");
                }
                else
                {
                    borrowingBooks.ReturnDate = DateTime.UtcNow;
                    borrowingBooks.IsReturned = true;
                    decimal fineAmount = 0;
                    if (DateTime.UtcNow > borrowingBooks.DueDate)
                    {
                        TimeSpan overdueDuration = DateTime.UtcNow - borrowingBooks.DueDate;
                        fineAmount = (decimal)overdueDuration.TotalDays * 5.00m; // Assuming $0.50 per day
                    }
                    borrowingBooks.FineAmount = fineAmount;
                    _context.Borrowings.Update(borrowingBooks);
                    //

                    var BorrowedBooks = await _context.Books.FirstOrDefaultAsync(b => b.Id == borrowingBooks.BookId);
                    BorrowedBooks.AvailableCopies += 1;
                    _context.Books.Update(BorrowedBooks);


                    await _context.SaveChangesAsync();
                    return Ok($"Book : {BorrowedBooks.Title} has been returned.");
                }
            }
            else
            {
                return NotFound("Invalid Book Id");
            }       
        }
    }
}
