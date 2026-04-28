namespace Library_Management_System.DTO.Borrowing
{
    public class GetBorrowingDto
    {
        public Guid Id { get; set; }
        public DateTime BorrowDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public bool IsReturned { get; set; }
        public decimal? FineAmount { get; set; }
        public DateTime CreatedAt { get; set; }
        // Navigation Properties
        public string UserName { get; set; }
        public string UserEmail { get; set; }
        public string BookTitle { get; set; }
        public string BookISBN { get; set; }
    }

}
