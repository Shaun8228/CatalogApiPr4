using System.ComponentModel.DataAnnotations;

namespace CatalogApi.Server.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(250)]
        public string? Description { get; set; }

        public List<Product> Products { get; set; } = new();
    }
}