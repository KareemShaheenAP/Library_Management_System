using System.ComponentModel.DataAnnotations;

namespace Library_Management_System.DTO.Borrowing
{
    public class CreateBorrowingDto
    {
        [Required]
        public Guid BookId { get; set; }
    }
}
