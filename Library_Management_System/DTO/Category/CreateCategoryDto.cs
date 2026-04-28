using System.ComponentModel.DataAnnotations;

namespace Library_Management_System.DTO.Category
{
    public class CreateCategoryDto
    {
        [Required]
        public string Name { get; set; }
        public string? Description { get; set; }
    }

}
