using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Bulky.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(30)]
        [Display(Name = "Category Name")]
        public string Name { get; set; } = string.Empty;
        
        [Display(Name = "Display Order")]
        // [ValidateNever]
        [Range(0, 100, ErrorMessage = "Display Order must be between 0 - 100")]
        public int? DisplayOrder { get; set; }
    }
}