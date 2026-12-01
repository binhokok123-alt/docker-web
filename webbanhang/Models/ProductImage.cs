using System.ComponentModel.DataAnnotations;

namespace webbanhang.Models
{
    public class ProductImage
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string ContentType { get; set; } = "application/octet-stream";

        [Required]
        public byte[] Data { get; set; } = Array.Empty<byte>();
    }
}
