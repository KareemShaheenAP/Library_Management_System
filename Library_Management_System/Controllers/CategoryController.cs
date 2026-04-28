using AutoMapper;
using Library_Management_System.Data;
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
    public class CategoryController : ControllerBase
    {
        private readonly ApplicationDBContext _context;
        private readonly IMapper _mapper;
        // Dependency injection of the database context
        public CategoryController(ApplicationDBContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        // Get all categories from the database and return them as a response
        [Authorize(Roles = "User,Admin,Librarian")]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var categories = await _context.Categories.Where(c => c.IsDeleted == false).ToListAsync();
            var categoryDTOs = _mapper.Map<List<GetCategoryDto>>(categories);
            return Ok(categoryDTOs);
        }
        //Get a category by its ID from the database and return it as a response
        [Authorize(Roles = "User,Admin,Librarian")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetId(Guid id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null)
            {
                return NotFound();
            }
            return Ok(category);
        }
        // Get categories from the database and return them as a response by books
        [Authorize(Roles = "User,Admin,Librarian")]
        [HttpGet("GetCategoryBooks/{id}/books")]
        public async Task<IActionResult> GetCategoryBooks(Guid id)
        {
            var categoryBooks = await _context.Books.Where(b => b.CategoryId == id && b.IsDeleted == false).ToListAsync();
            return Ok(categoryBooks);
        }
        // post method to add a new category to the database using the AddCategory DTO
        [Authorize(Roles = "Admin,Librarian")]
        [HttpPost]
        public async Task<IActionResult> AddCategory([FromForm] CreateCategoryDto category)
        {
            // Using AutoMapper to map the AddCategory DTO to the Category model
            var newCategory = _mapper.Map<Category>(category);
            newCategory.CreatedBy = User.Identity?.Name;
            newCategory.CreatedAt = DateTime.UtcNow;

            await _context.Categories.AddAsync(newCategory);
            await _context.SaveChangesAsync();
            return Ok(category);
        }
        // Update a category by its ID using the EditCategory DTO and saving the changes to the database
        [Authorize(Roles = "Admin,Manager")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCatgory(Guid id, [FromForm] UpdateCategoryDto UpdateCategoty)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null)
            {
                return NotFound();
            }
            category.Name = UpdateCategoty.Name;
            category.Description = UpdateCategoty.Description;
            category.UpdatedAt = DateTime.UtcNow;
            category.UpdatedBy = User.Identity?.Name;

            _context.Categories.Update(category);
            await _context.SaveChangesAsync();
            return Ok(UpdateCategoty);
        }

        // Soft delete a category by setting its IsDeleted property to true and updating it in the database
        [Authorize(Roles = "Admin")]
        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> SoftDelete(Guid id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null)
            {
                return NotFound();
            }
            category.IsDeleted = true;
            category.DeletedAt = DateTime.UtcNow;
            category.DeletedBy = User.Identity?.Name;

            _context.Categories.Update(category); // No Await in update
            await _context.SaveChangesAsync();
            return Ok(category);
        }
        //// Hard delete a category by removing it from the database
        //[Authorize(Roles = "Admin,Manager")]
        //[HttpDelete("HardDelete/{id}")]
        //public async Task<IActionResult> HardDelete(Guid id)
        //{
        //    var category = await _context.Categories.FindAsync(id);
        //    if (category == null)
        //    {
        //        return NotFound();
        //    }
        //    _context.Categories.Remove(category);
        //    await _context.SaveChangesAsync();
        //    return Ok(category);
        //}
        
    }
}
