using System.ComponentModel.DataAnnotations;

namespace LozCorps.DTOs
{
    public class CreateGuardDto
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Shift { get; set; } = string.Empty;
    }
}
