using System.ComponentModel.DataAnnotations;

namespace Library_Management_System.DTO.Category
{
    public class UpdateCategoryDto
    {
        [Required]
        public string Name { get; set; }
        public string? Description { get; set; }
    }

}
