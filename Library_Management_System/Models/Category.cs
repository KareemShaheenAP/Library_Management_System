using Library_Management_System.Common;

namespace Library_Management_System.Models
{
    public class Category : Base
    {
        public string Name { get; set; }
        public string? Description { get; set; }

        // Navigation Properties
        public ICollection<Book> Books { get; set; }
    }
}
