using System.ComponentModel.DataAnnotations;

namespace webbanhang.Models
{
    public class DataProtectionKey
    {
        public int Id { get; set; }

        [MaxLength(500)]
        public string? FriendlyName { get; set; }

        [Required]
        public string Xml { get; set; } = string.Empty;
    }
}
