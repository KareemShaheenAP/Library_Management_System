using Library_Management_System.Common;

namespace Library_Management_System.Models
{
    public class Book : Base
    {
        public string? Title { get; set; }
        public string? ISBN { get; set; }
        public string? Description { get; set; }
        public int? PublicationYear { get; set; }
        public int? TotalCopies { get; set; }
        public int? AvailableCopies { get; set; }
        public decimal? Price { get; set; }

        // Foreign Keys
        public Guid AuthorId { get; set; }
        public Guid CategoryId { get; set; }

        // Navigation Properties
        public Author Author { get; set; }
        public Category Category { get; set; }
        public ICollection<Borrowing> Borrowings { get; set; }
    }
}
