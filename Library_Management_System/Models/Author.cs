using Library_Management_System.Common;

namespace Library_Management_System.Models
{
    public class Author : Base
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string? Biography { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? Nationality { get; set; }

        // Navigation Properties
        public ICollection<Book> Books { get; set; }

    }

}
