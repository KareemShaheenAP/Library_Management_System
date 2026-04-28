using System.ComponentModel.DataAnnotations;

namespace Library_Management_System.DTO.Book
{
    public class CreateBookDto
    {
        [Required]
        public string Title { get; set; }
        [Required]
        public string ISBN { get; set; }
        public string? Description { get; set; }
        [Required]
        [Range(1000, 2024)]
        public int PublicationYear { get; set; }
        [Required]
        [Range(1, int.MaxValue)]
        public int TotalCopies { get; set; }
        public int? AvailableCopies { get; set; }
        public decimal? Price { get; set; }
        [Required]
        public Guid AuthorId { get; set; }
        [Required]
        public Guid CategoryId { get; set; }
    }
}
