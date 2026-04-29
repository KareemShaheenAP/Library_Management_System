using AutoMapper.Configuration.Annotations;
using Library_Management_System.Common;

namespace Library_Management_System.Models
{
    public class Borrowing : Base
    {
        public DateTime BorrowDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public bool IsReturned { get; set; } = false;
        public decimal? FineAmount { get; set; }

        // Foreign Keys
        public string UserId { get; set; } // ApplicationUser Id (string)
        public Guid BookId { get; set; }

        // Navigation Properties
        public AppUser User { get; set; }
        public Book Book { get; set; }
    }

}
