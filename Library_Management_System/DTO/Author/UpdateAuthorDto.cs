using System.ComponentModel.DataAnnotations;

namespace Library_Management_System.DTO.Author
{
    public class UpdateAuthorDto
    {
        [Required]
        public string FirstName { get; set; }
        [Required]
        public string LastName { get; set; }
        public string? Biography { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? Nationality { get; set; }
    }

}
