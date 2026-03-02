using System.ComponentModel.DataAnnotations;

namespace LozCorps.DTOs
{
    public class UpdateGuardDto
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        public string Shift { get; set; } = string.Empty;
    }
}
