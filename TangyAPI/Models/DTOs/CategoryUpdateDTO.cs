using System.ComponentModel.DataAnnotations;

namespace TangyAPI.Models.DTOs
{
    public class CategoryUpdateDTO
    {
        [Required(ErrorMessage = "Category name is required.")]
        [StringLength(30, ErrorMessage = "Category name cannot exceed 100 characters.")]
        public required string Name { get; set; }
    }
}
