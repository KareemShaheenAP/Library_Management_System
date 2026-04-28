namespace Library_Management_System.DTO.Book
{
    public class UpdateBookDto
    {
        public string? Title { get; set; }
        public string? ISBN { get; set; }
        public string? Description { get; set; }
        public int? PublicationYear { get; set; }
        public int? TotalCopies { get; set; }
        public decimal? Price { get; set; }
        public Guid? AuthorId { get; set; }
        public Guid? CategoryId { get; set; }
    }
}
