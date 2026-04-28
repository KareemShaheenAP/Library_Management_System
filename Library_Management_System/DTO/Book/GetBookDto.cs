namespace Library_Management_System.DTO.Book
{
    public class GetBookDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string ISBN { get; set; }
        public string? Description { get; set; }
        public int PublicationYear { get; set; }
        public int TotalCopies { get; set; }
        public int AvailableCopies { get; set; }
        public decimal? Price { get; set; }
        public DateTime CreatedAt { get; set; }
        // Navigation Properties
        public string AuthorName { get; set; }
        public string CategoryName { get; set; }
    }
}
